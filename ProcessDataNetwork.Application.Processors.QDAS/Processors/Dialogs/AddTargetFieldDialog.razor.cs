using Microsoft.AspNetCore.Components;
using MudBlazor;
using ProcessDataNetwork.Application.Processors.QDAS.Configuration.Enums;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model;
using ProcessDataNetwork.Application.Processors.QDAS.MetaData.Model.Enums;
using MaterialSymbols = MudBlazor.FontIcons.MaterialSymbols;


namespace ProcessDataNetwork.Application.Processors.QDAS.Processors.Dialogs;

public partial class AddTargetFieldDialog
{
    private QDasTargetFieldInfo? _selected;
    private QDasTargetScope _selectedScope = QDasTargetScope.Part;

    [CascadingParameter] IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public List<QDasTargetFieldInfo> AvailableTargetFields { get; set; } = default!;
    [Parameter] public HashSet<string> AlreadyMappedKFields { get; set; } = default!;
    [Parameter] public List<QDasSourceFieldInfo> AvailableSourceFields { get; set; } = default!;

    private IEnumerable<QDasTargetFieldInfo> FilteredFields =>
        AvailableTargetFields
            .Where(f => f.TargetScope == _selectedScope && !AlreadyMappedKFields.Contains(f.KField))
            .OrderBy(f => f.KField);

    protected override void OnInitialized()
    {
        AutoSelectFirst();
    }

    private void AutoSelectFirst()
    {
        var first = FilteredFields.FirstOrDefault();
        if (first is not null)
            _selected = first;
    }

    private void Add()
    {
        if (_selected is not null)
            MudDialog.Close(DialogResult.Ok(_selected));
    }

    private string GetScopeIcon(QDasTargetScope scope) => scope switch
    {
        QDasTargetScope.Part => MaterialSymbols.Outlined.Extension,
        QDasTargetScope.Characteristic => MaterialSymbols.Outlined.Tune,
        QDasTargetScope.Measurement => MaterialSymbols.Outlined.Straighten,
        _ => MaterialSymbols.Outlined.Help
    };

    private string GetValueTypeIcon(KFieldValueType type) => type switch
    {
        KFieldValueType.Number => MaterialSymbols.Outlined.Numbers,
        KFieldValueType.Ascii => MaterialSymbols.Outlined.TextFields,
        _ => MaterialSymbols.Outlined.Help
    };

    private void Cancel() => MudDialog.Cancel();

    protected override void OnParametersSet()
    {
        // Reapply selection on scope change
        AutoSelectFirst();
    }

}