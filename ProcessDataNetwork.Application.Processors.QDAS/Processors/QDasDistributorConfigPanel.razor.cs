using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Validation;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Profiles;
using ProcessDataNetwork.Application.Processors.QDAS.Processors.Dialogs;
using QDasFieldMapping = ProcessDataNetwork.Application.Processors.QDAS.Configuration.Models.QDasFieldMapping;
using MaterialSymbols = MudBlazor.FontIcons.MaterialSymbols;
using ProcessDataNetwork.Application.Processors.QDAS.Enums;

namespace ProcessDataNetwork.Application.Processors.QDAS.Processors;

public partial class QDasDistributorConfigPanel
{
    [CascadingParameter(Name = "ThemeMode")]
    public bool IsDarkMode { get; set; }

    [Inject] public IDialogService DialogService { get; set; } = default!;
    [Inject] public IQDasMappingMetadataProvider MetadataProvider { get; set; } = default!;
    [Inject] public ISnackbar Snackbar { get; set; } = default!;
    [Inject] public IQDasMappingValidator Validator { get; set; } = default!;

    private List<QDasSourceFieldInfo> AvailableSourceFields { get; set; } = [];
    private List<QDasTargetFieldInfo> AvailableTargetFields { get; set; } = [];
    private List<QDasMappingProfileTemplate> ProfileTemplates { get; set; } = [];

    private QDasMappingProfileTemplate? _selectedProfile;

    // non-null after successful initialization
    private QDasMappingMetadata _metadata = default!;

    private string? _selectedKey;

    private Dictionary<string, QDasTargetFieldInfo> TargetMap { get; set; } = new();
    private HashSet<string> RequiredKFields = new();
    private HashSet<string> CatalogKFields = new();
    private HashSet<string> InternalKFields = new();

    bool openRunModeInfoPopover;
    void ToggleRunModeInfoPopover() => openRunModeInfoPopover = !openRunModeInfoPopover;

    protected override async Task OnInitializedAsync()
    {
        InitializeOptions();

        var metadata = await MetadataProvider.GetMetadata();
        if (metadata is null)
        {
            Snackbar.Add("Failed to load Q-DAS metadata.", Severity.Error);
            return;
        }
        _metadata = metadata;

        AvailableSourceFields = _metadata.AllSourceFields;
        AvailableTargetFields = _metadata.AllTargetFields;
        RequiredKFields = _metadata.RequiredTargetFields.Select(f => f.KField).ToHashSet();
        CatalogKFields = _metadata.CatalogTargetFields.Select(f => f.KField).ToHashSet();
        InternalKFields = _metadata.InternalMappedTargetFields.Select(f => f.KField).ToHashSet();
        ProfileTemplates = _metadata.ProfileTemplates;

        TargetMap = AvailableTargetFields.ToDictionary(f => f.KField, f => f);
        EnsureRequiredAndInternalFields();

        OnChanged();
    }

    private void UpdateSourcePath(QDasFieldMapping mapping, string newValue)
    {
        mapping.SourcePath = newValue;
        OnChanged();
    }

    private void DryRunModeChanged(QdasDistributorRunMode qdasDistributorRunMode)
    {
        Options.QdasDistributorRunMode = qdasDistributorRunMode;
        OnChanged();
    }

    private void ValidateMappings()
    {
        var errors = Validator.Validate(Options.MappingProfile, _metadata).Result;

        if (errors.Count == 0)
        {
            Snackbar.Add("Processor configuration is valid.", Severity.Success);
        }
        else
        {
            foreach (var error in errors)
                Snackbar.Add(error, Severity.Error);
        }
    }

    private RenderFragment GetValueTypeIcon(KFieldValueType type) => builder =>
    {
        var icon = type switch
        {
            KFieldValueType.Number => MaterialSymbols.Outlined.Numbers,
            KFieldValueType.Ascii  => MaterialSymbols.Outlined.TextFields,
            _                      => MaterialSymbols.Outlined.Help
        };

        builder.OpenComponent<MudIcon>(0);
        builder.AddAttribute(1, "Icon", icon);
        builder.AddAttribute(2, "Size", Size.Small);
        builder.CloseComponent();
    };

    private async Task OpenAddTargetFieldDialog()
    {
        var options = new DialogOptions { CloseOnEscapeKey = true };

        var parameters = new DialogParameters
        {
            { nameof(AddTargetFieldDialog.AvailableTargetFields), AvailableTargetFields },
            { nameof(AddTargetFieldDialog.AvailableSourceFields), AvailableSourceFields },
            { nameof(AddTargetFieldDialog.AlreadyMappedKFields), Options.MappingProfile.Mappings.Select(m => m.TargetKField).ToHashSet() }
        };

        var dialog = await DialogService.ShowAsync<AddTargetFieldDialog>("Add target field", parameters, options);
        var result = await dialog.Result;

        if (result is { Canceled: false } && result.Data is QDasTargetFieldInfo selected)
        {
            Options.MappingProfile.Mappings.Add(
                new QDasFieldMapping
                {
                    TargetKField  = selected.KField,
                    TargetScope   = selected.TargetScope,
                    Description   = selected.QDasDescription,
                    FieldKind     = selected.IsCatalogField ? QDasFieldKind.Catalog : QDasFieldKind.Regular,
                    IsCatalogValue= selected.IsCatalogField,
                    SourcePath    = string.Empty,
                });
        }

        EnsureRequiredAndInternalFields();
        OnChanged();
    }

    private void RemoveMapping(QDasFieldMapping mapping)
    {
        if (!RequiredKFields.Contains(mapping.TargetKField))
            Options.MappingProfile.Mappings.Remove(mapping);

        EnsureRequiredAndInternalFields();
        OnChanged();
    }

    // REVERTED to your original implementation
    private void ApplySelectedProfile()
    {
        if (_selectedProfile is null)
            return;

        Options.MappingProfile.Mappings = _selectedProfile.Mappings.Select(m => new QDasFieldMapping
        {
            TargetKField  = m.TargetKField,
            SourcePath    = m.SourcePath,
            TargetScope   = TargetMap[m.TargetKField].TargetScope,
            Description   = TargetMap[m.TargetKField].QDasDescription,
            IsCatalogValue= TargetMap[m.TargetKField].IsCatalogField,
            FieldKind     = TargetMap[m.TargetKField].IsCatalogField ? QDasFieldKind.Catalog : QDasFieldKind.Regular,
        }).ToList();

        EnsureRequiredAndInternalFields();
        OnChanged();
    }

    private void ResetToDefaults()
    {
        Options.MappingProfile.Mappings = AvailableTargetFields
            .Where(t => RequiredKFields.Contains(t.KField) || _metadata.DefaultProfileTargetFields.Any(d => d.KField == t.KField))
            .DistinctBy(t => t.KField)
            .OrderBy(t => t.KField)
            .Select(t => new QDasFieldMapping
            {
                TargetKField  = t.KField,
                TargetScope   = t.TargetScope,
                Description   = t.QDasDescription,
                IsCatalogValue= t.IsCatalogField,
                FieldKind     = t.IsCatalogField ? QDasFieldKind.Catalog : QDasFieldKind.Regular,
                SourcePath    = string.Empty
            })
            .ToList();

        EnsureRequiredAndInternalFields();
        OnChanged();
    }

    private void EnsureRequiredAndInternalFields()
    {
        var existingKFields = Options.MappingProfile.Mappings.Select(m => m.TargetKField).ToHashSet();

        var requiredFields = _metadata.RequiredTargetFields
            .Where(f => !existingKFields.Contains(f.KField))
            .Select(f => new QDasFieldMapping
            {
                TargetKField  = f.KField,
                TargetScope   = f.TargetScope,
                Description   = f.QDasDescription,
                FieldKind     = f.IsCatalogField ? QDasFieldKind.Catalog : QDasFieldKind.Regular,
                IsCatalogValue= f.IsCatalogField,
                SourcePath    = string.Empty
            });

        var internalFields = _metadata.InternalMappedTargetFields
            .Where(f => !existingKFields.Contains(f.KField))
            .Select(f => new QDasFieldMapping
            {
                TargetKField  = f.KField,
                TargetScope   = f.TargetScope,
                Description   = f.QDasDescription,
                FieldKind     = f.IsCatalogField ? QDasFieldKind.Catalog : QDasFieldKind.Regular,
                IsCatalogValue= false,
                SourcePath    = string.Empty
            });

        Options.MappingProfile.Mappings.AddRange(requiredFields);
        Options.MappingProfile.Mappings.AddRange(internalFields);
    }

    private void ClearAllMappings()
    {
        Options.MappingProfile.Mappings.Clear();
        EnsureRequiredAndInternalFields();
        OnChanged();
    }

    private void AddKey()
    {
        if (!string.IsNullOrWhiteSpace(_selectedKey) &&
            !Options.MappingProfile.PartGroupingKeys.Contains(_selectedKey))
        {
            Options.MappingProfile.PartGroupingKeys.Add(_selectedKey);
            _selectedKey = null;
        }

        OnChanged();
    }

    private void RemoveKey(string key)
    {
        Options.MappingProfile.PartGroupingKeys.Remove(key);
        OnChanged();
    }

    private string GetRowStyle(QDasFieldMapping mapping, bool isInternal)
    {
        if (!isInternal && string.IsNullOrWhiteSpace(mapping.SourcePath))
        {
            return IsDarkMode
                ? "border: 1px solid #fbbc04; background-color: #4A3A2A;"
                : "border: 1px solid #fbbc04; background-color: #fff4e5;";
        }

        return "border: 1px solid #aaa; background-color: transparent;";
    }
}
