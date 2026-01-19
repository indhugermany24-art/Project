using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Fields;

namespace ProcessDataNetwork.Application.Processors.QDAS.Models
{
	public class QDasCharacteristic
	{
		public string? PartNumber { get; set; }
		public IList<QDasMeasurement> Measurements { get; set; } = [];

        /// <summary>
        /// K2001 - Characteristic number
        /// </summary>
		[QDasField(Name = CharacteristicFields.Number, Description = "Characteristic number", IsInternallyMapped = true, InternalMDescription = "Taken from Parameter.Name")]
		public string? Number { get; set; }

        /// <summary>
        /// K2002 - Characteristic description
        /// </summary>
		[QDasField(Name = CharacteristicFields.Description, Description = "Characteristic description")]
		public string? Description { get; set; }

        /// <summary>
        /// K2003 - Characteristic Abbreviation
        /// </summary>
		[QDasField(Name = CharacteristicFields.Abbreviation, Description = "Characteristic Abbreviation")]
		public string? Abbreviation { get; set; }

        /// <summary>
        /// K2004 - Characteristic Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.Type, Description = "Characteristic Type")]
		public int Type { get; set; }

        /// <summary>
        /// K2005 - Characteristic Class
        /// </summary>
		[QDasField(Name = CharacteristicFields.Class, Description = "Characteristic Class")]
		public int Class { get; set; }

        /// <summary>
        /// K2006 - Control Item
        /// </summary>
		[QDasField(Name = CharacteristicFields.ControlItem, Description = "Control Item")]
		public int ControlItem { get; set; }

        /// <summary>
        /// K2007 - Control Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.ControlType, Description = "Control Type")]
		public int ControlType { get; set; }

        /// <summary>
        /// K2008 - Group Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.GroupType, Description = "Group Type")]
		public int GroupType { get; set; }

        /// <summary>
        /// K2009 - Measured Quantity
        /// </summary>
		[QDasField(Name = CharacteristicFields.MeasuredQuantity, Description = "Measured Quantity")]
		public int MeasuredQuantity { get; set; }

        /// <summary>
        /// K2011 - Saved Distribution
        /// </summary>
		[QDasField(Name = CharacteristicFields.SavedDistribution, Description = "Saved Distribution")]
		public int SavedDistribution { get; set; }

        /// <summary>
        /// K2013 - Natural Class Width
        /// </summary>
		[QDasField(Name = CharacteristicFields.NaturalClassWidth, Description = "Natural Class Width")]
		public float NaturalClassWidth { get; set; }

        /// <summary>
        /// K2015 - Tool Wear Type (Trend)
        /// </summary>
		[QDasField(Name = CharacteristicFields.ToolWearType, Description = "Tool Wear Type (Trend)")]
		public int ToolWearType { get; set; }

        /// <summary>
        /// K2016 - 100 % Measurement
        /// </summary>
		[QDasField(Name = CharacteristicFields.CompleteMeasurement, Description = "100 % Measurement")]
		public int CompleteMeasurement { get; set; }

        /// <summary>
        /// K2017 - Alarm Detection Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.AlarmDetectionType, Description = "Alarm Detection Type")]
		public int AlarmDetectionType { get; set; }

        /// <summary>
        /// K2018 - Acceptance Limit Extended
        /// </summary>
		[QDasField(Name = CharacteristicFields.AcceptanceLimitExtended, Description = "Acceptance Limit Extended")]
		public int AcceptanceLimitExtended { get; set; }

        /// <summary>
        /// K2019 - Ordinal Classes Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.OrdinalClassesCatalogue, Description = "Ordinal Classes Catalogue")]
		public int OrdinalClassesCatalogue { get; set; }

        /// <summary>
        /// K2021 - Logical Operation Formula
        /// </summary>
		[QDasField(Name = CharacteristicFields.LogicalOperationFormula, Description = "Logical Operation Formula")]
		public string? LogicalOperationFormula { get; set; }

        /// <summary>
        /// K2022 - Decimal Places
        /// </summary>
		[QDasField(Name = CharacteristicFields.DecimalPlaces, Description = "Decimal Places")]
		public int DecimalPlaces { get; set; }

        /// <summary>
        /// K2023 - Transformation Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.TransformationType, Description = "Transformation Type")]
		public int TransformationType { get; set; }

        /// <summary>
        /// K2024 - Transformation Parameter A
        /// </summary>
		[QDasField(Name = CharacteristicFields.TransformationParameterA, Description = "Transformation Parameter A")]
		public float TransformationParameterA { get; set; }

        /// <summary>
        /// K2025 - Transformation Parameter B
        /// </summary>
		[QDasField(Name = CharacteristicFields.TransformationParameterB, Description = "Transformation Parameter B")]
		public float TransformationParameterB { get; set; }

        /// <summary>
        /// K2026 - Transformation Parameter C
        /// </summary>
		[QDasField(Name = CharacteristicFields.TransformationParameterC, Description = "Transformation Parameter C")]
		public float TransformationParameterC { get; set; }

        /// <summary>
        /// K2027 - Transformation Parameter D
        /// </summary>
		[QDasField(Name = CharacteristicFields.TransformationParameterD, Description = "Transformation Parameter D")]
		public float TransformationParameterD { get; set; }

        /// <summary>
        /// K2028 - Natural Distribution
        /// </summary>
		[QDasField(Name = CharacteristicFields.NaturalDistribution, Description = "Natural Distribution")]
		public int NaturalDistribution { get; set; }

        /// <summary>
        /// K2030 - Group Number / ELS-Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.GroupNumber, Description = "Group Number / ELS-Number")]
		public int GroupNumber { get; set; }

        /// <summary>
        /// K2031 - Group Element Number / ELS Number for error type of a ELS
        /// </summary>
		[QDasField(Name = CharacteristicFields.GroupElementNumber, Description = "Group Element Number / ELS Number for error type of a ELS")]
		public int GroupElementNumber { get; set; }

        /// <summary>
        /// K2035 - Calibration Date
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationDate, Description = "Calibration Date")]
		public DateTime CalibrationDate { get; set; }

        /// <summary>
        /// K2041 - Recording Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.RecordingType, Description = "Recording Type")]
		public int RecordingType { get; set; }

        /// <summary>
        /// K2042 - Recording Device Number
        /// </summary>
				[QDasField(Name = CharacteristicFields.RecordingDeviceNumber, Description = "Recording Device Number")]
		public int RecordingDeviceNumber { get; set; }

        /// <summary>
        /// K2043 - Recording Device Name
        /// </summary>
		[QDasField(Name = CharacteristicFields.RecordingDeviceName, Description = "Recording Device Name")]
		public string? RecordingDeviceName { get; set; }

        /// <summary>
        /// K2044 - Recording Device Index
        /// </summary>
		[QDasField(Name = CharacteristicFields.RecordingDeviceIndex, Description = "Recording Device Index")]
		public int RecordingDeviceIndex { get; set; }

        /// <summary>
        /// K2045 - Recording Channel
        /// </summary>
		[QDasField(Name = CharacteristicFields.RecordingChannel, Description = "Recording Channel")]
		public int RecordingChannel { get; set; }

        /// <summary>
        /// K2046 - Recording Sub-channel
        /// </summary>
		[QDasField(Name = CharacteristicFields.RecordingSubchannel, Description = "Recording Sub-channel")]
		public int RecordingSubchannel { get; set; }

        /// <summary>
        /// K2047 - Software Requirement Index
        /// </summary>
		[QDasField(Name = CharacteristicFields.SoftwareRequirementIndex, Description = "Software Requirement Index")]
		public int SoftwareRequirementIndex { get; set; }

        /// <summary>
        /// K2048 - Takeover Channel
        /// </summary>
		[QDasField(Name = CharacteristicFields.TakeoverChannel, Description = "Takeover Channel")]
		public int TakeoverChannel { get; set; }

        /// <summary>
        /// K2049 - Channel Initialization-Index
        /// </summary>
		[QDasField(Name = CharacteristicFields.ChannelInitializationIndex, Description = "Channel Initialization-Index")]
		public int ChannelInitializationIndex { get; set; }

        /// <summary>
        /// K2051 - Interface
        /// </summary>
		[QDasField(Name = CharacteristicFields.Interface, Description = "Interface")]
		public int Interface { get; set; }

        /// <summary>
        /// K2052 - Baud Rate
        /// </summary>
		[QDasField(Name = CharacteristicFields.BaudRate, Description = "Baud Rate")]
		public int BaudRate { get; set; }

        /// <summary>
        /// K2053 - IRQ Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.IrqNumber, Description = "IRQ Number")]
		public int IrqNumber { get; set; }

        /// <summary>
        /// K2054 - Parity
        /// </summary>
		[QDasField(Name = CharacteristicFields.Parity, Description = "Parity")]
		public int Parity { get; set; }

        /// <summary>
        /// K2055 - Data Bits
        /// </summary>
		[QDasField(Name = CharacteristicFields.DataBits, Description = "Data Bits")]
		public int DataBits { get; set; }

        /// <summary>
        /// K2056 - Stop Bits
        /// </summary>
		[QDasField(Name = CharacteristicFields.StopBits, Description = "Stop Bits")]
		public int StopBits { get; set; }

        /// <summary>
        /// K2060 - Events Catalogue(action code)
        /// </summary>
		[QDasField(Name = CharacteristicFields.EventsCatalogue, Description = "Events Catalogue(action code)")]
		public int EventsCatalogue { get; set; }

        /// <summary>
        /// K2061 - Process Parameter Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProcessParameterCatalogue, Description = "Process Parameter Catalogue")]
		public int ProcessParameterCatalogue { get; set; }

        /// <summary>
        /// K2062 - Cavity Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.CavityCatalogue, Description = "Cavity Catalogue")]
		public int CavityCatalogue { get; set; }

        /// <summary>
        /// K2063 - Machine catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.MachineCatalogue, Description = "Machine catalogue")]
		public int MachineCatalogue { get; set; }

        /// <summary>
        /// K2064 - Gage Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageCatalogue, Description = "Gage Catalogue")]
		public int GageCatalogue { get; set; }

        /// <summary>
        /// K2065 - Operator Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.OperatorCatalogue, Description = "Operator Catalogue")]
		public int OperatorCatalogue { get; set; }

        /// <summary>
        /// K2066 - Sub-catalogue K0061
        /// </summary>
		[QDasField(Name = CharacteristicFields.SubcatalogueK0061, Description = "Sub-catalogue K0061")]
		public int SubcatalogueK0061 { get; set; }

        /// <summary>
        /// K2067 - Sub-catalogue K0062
        /// </summary>
		[QDasField(Name = CharacteristicFields.SubcatalogueK0062, Description = "Sub-catalogue K0062")]
		public int SubcatalogueK0062 { get; set; }

        /// <summary>
        /// K2068 - Sub-catalogue K0063
        /// </summary>
		[QDasField(Name = CharacteristicFields.SubcatalogueK0063, Description = "Sub-catalogue K0063")]
		public int SubcatalogueK0063 { get; set; }

        /// <summary>
        /// K2071 - Accumulating Constant
        /// </summary>
		[QDasField(Name = CharacteristicFields.AccumulatingConstant, Description = "Accumulating Constant")]
		public float AccumulatingConstant { get; set; }

        /// <summary>
        /// K2072 - Multiplication Factor
        /// </summary>
		[QDasField(Name = CharacteristicFields.MultiplicationFactor, Description = "Multiplication Factor")]
		public float MultiplicationFactor { get; set; }

        /// <summary>
        /// K2073 - Dimension Of The Calibration Master
        /// </summary>
		[QDasField(Name = CharacteristicFields.DimensionOfTheCalibrationMaster, Description = "Dimension Of The Calibration Master")]
		public float DimensionOfTheCalibrationMaster { get; set; }

        /// <summary>
        /// K2074 - Actual Offset For Calibration Measurements
        /// </summary>
		[QDasField(Name = CharacteristicFields.ActualOffsetForCalibrationMeasurements, Description = "Actual Offset For Calibration Measurements")]
		public float ActualOffsetForCalibrationMeasurements { get; set; }

        /// <summary>
        /// K2075 - Amplification Factor For Calibration Measurements
        /// </summary>
		[QDasField(Name = CharacteristicFields.AmplificationFactorForCalibrationMeasurements, Description = "Amplification Factor For Calibration Measurements")]
		public float AmplificationFactorForCalibrationMeasurements { get; set; }

		//This is dup in specification
        /// <summary>
        /// K2076 - Calibration Date
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationDate1, Description = "Calibration Date")]
		public DateTime CalibrationDate1 { get; set; }

        /// <summary>
        /// K2080 - Characteristic Status(activated, deactivated)
        /// </summary>
		[QDasField(Name = CharacteristicFields.CharacteristicStatus, Description = "Characteristic Status(activated, deactivated)")]
		public int CharacteristicStatus { get; set; }

        /// <summary>
        /// K2091 - Characteristic Index
        /// </summary>
		[QDasField(Name = CharacteristicFields.CharacteristicIndex, Description = "Characteristic Index")]
		public string? CharacteristicIndex { get; set; }

        /// <summary>
        /// K2092 - Characteristic Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.CharacteristicText, Description = "Characteristic Text")]
		public string? CharacteristicText { get; set; }

        /// <summary>
        /// K2093 - Processing Status
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProcessingStatus, Description = "Processing Status")]
		public string? ProcessingStatus { get; set; }

        /// <summary>
        /// K2095 - Element Code
        /// </summary>
		[QDasField(Name = CharacteristicFields.ElementCode, Description = "Element Code")]
		public string? ElementCode { get; set; }

        /// <summary>
        /// K2096 - Element Index
        /// </summary>
		[QDasField(Name = CharacteristicFields.ElementIndex, Description = "Element Index")]
		public string? ElementIndex { get; set; }

        /// <summary>
        /// K2097 - Element Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.ElementText, Description = "Element Text")]
		public string? ElementText { get; set; }

        /// <summary>
        /// K2098 - Element Address
        /// </summary>
		[QDasField(Name = CharacteristicFields.ElementAddress, Description = "Element Address")]
		public string? ElementAddress { get; set; }

        /// <summary>
        /// K2100 - Target Value
        /// </summary>
				[QDasField(Name = CharacteristicFields.TargetValue, Description = "Target Value")]
		public float TargetValue { get; set; }

        /// <summary>
        /// K2101 - Nominal Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.NominalValue, Description = "Nominal Value")]
		public float NominalValue { get; set; }

        /// <summary>
        /// K2102 - Pmax
        /// </summary>
		[QDasField(Name = CharacteristicFields.Pmax, Description = "Pmax")]
		public float Pmax { get; set; }

        /// <summary>
        /// K2103 - Tolerance Class
        /// </summary>
		[QDasField(Name = CharacteristicFields.ToleranceClass, Description = "Tolerance Class")]
		public string? ToleranceClass { get; set; }

        /// <summary>
        /// K2104 - Tolerance Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.ToleranceValue, Description = "Tolerance Value")]
		public int ToleranceValue { get; set; }

        /// <summary>
        /// K2105 - Parts OK At Censoring
        /// </summary>
		[QDasField(Name = CharacteristicFields.PartsOkAtCensoring, Description = "Parts OK At Censoring")]
		public int PartsOkAtCensoring { get; set; }

        /// <summary>
        /// K2110 - Lower Specification Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerSpecificationLimit, Description = "Lower Specification Limit")]
		public float LowerSpecificationLimit { get; set; }

        /// <summary>
        /// K2111 - Upper Specification Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperSpecificationLimit, Description = "Upper Specification Limit")]
		public float UpperSpecificationLimit { get; set; }

        /// <summary>
        /// K2112 - Lower Allowance
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerAllowance, Description = "Lower Allowance")]
		public float LowerAllowance { get; set; }

        /// <summary>
        /// K2113 - Upper Allowance
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperAllowance, Description = "Upper Allowance")]
		public float UpperAllowance { get; set; }

        /// <summary>
        /// K2114 - Lower Scrap Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerScrapLimit, Description = "Lower Scrap Limit")]
		public float LowerScrapLimit { get; set; }

        /// <summary>
        /// K2115 - Upper Scrap Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperScrapLimit, Description = "Upper Scrap Limit")]
		public float UpperScrapLimit { get; set; }

        /// <summary>
        /// K2116 - Lower Acceptance Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerAcceptanceLimit, Description = "Lower Acceptance Limit")]
		public float TargetVLowerAcceptanceLimitalue { get; set; }

        /// <summary>
        /// K2117 - Upper Acceptance Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperAcceptanceLimit, Description = "Upper Acceptance Limit")]
		public float UpperAcceptanceLimit { get; set; }

        /// <summary>
        /// K2120 - Lower Limit Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerLimitType, Description = "Lower Limit Type")]
		public int LowerLimitType { get; set; }

        /// <summary>
        /// K2121 - Upper Limit Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperLimitType, Description = "Upper Limit Type")]
		public int UpperLimitType { get; set; }

        /// <summary>
        /// K2130 - Lower Plausibility Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerPlausibilityLimit, Description = "Lower Plausibility Limit")]
		public float LowerPlausibilityLimit { get; set; }

        /// <summary>
        /// K2131 - Upper Plausibility Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperPlausibilityLimit, Description = "Upper Plausibility Limit")]
		public float UpperPlausibilityLimit { get; set; }

        /// <summary>
        /// K2135 - Lower Class Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.LowerClassLimit, Description = "Lower Class Limit")]
		public float LowerClassLimit { get; set; }

        /// <summary>
        /// K2136 - Upper Class Limit
        /// </summary>
		[QDasField(Name = CharacteristicFields.UpperClassLimit, Description = "Upper Class Limit")]
		public float UpperClassLimit { get; set; }

        /// <summary>
        /// K2137 - Number Of Classes
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfClasses, Description = "Number Of Classes")]
		public int NumberOfClasses { get; set; }

        /// <summary>
        /// K2138 - Classification Source
        /// </summary>
		[QDasField(Name = CharacteristicFields.ClassificationSource, Description = "Classification Source")]
		public int ClassificationSource { get; set; }

        /// <summary>
        /// K2139 - Classification Model Source
        /// </summary>
		[QDasField(Name = CharacteristicFields.ClassificationModelSource, Description = "Classification Model Source")]
		public int ClassificationModelSource { get; set; }

        /// <summary>
        /// K2141 - Unit
        /// </summary>
		[QDasField(Name = CharacteristicFields.Unit, Description = "Unit")]
		public int Unit { get; set; }

        /// <summary>
        /// K2142 - Unit Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.UnitDescription, Description = "Unit Description")]
		public string? UnitDescription { get; set; }

        /// <summary>
        /// K2143 - Unit Relative Axis
        /// </summary>
		[QDasField(Name = CharacteristicFields.UnitRelativeAxis, Description = "Unit Relative Axis")]
		public string? UnitRelativeAxis { get; set; }

        /// <summary>
        /// K2144 - Addition Constant Relative Axis
        /// </summary>
		[QDasField(Name = CharacteristicFields.AdditionConstantRelativeAxis, Description = "Addition Constant Relative Axis")]
		public float AdditionConstantRelativeAxis { get; set; }

        /// <summary>
        /// K2145 - Multiplication Factor Relative Axis
        /// </summary>
		[QDasField(Name = CharacteristicFields.MultiplicationFactorRelativeAxis, Description = "Multiplication Factor Relative Axis")]
		public float MultiplicationFactorRelativeAxis { get; set; }

        /// <summary>
        /// K2146 - Decimal Places Relative Axis
        /// </summary>
		[QDasField(Name = CharacteristicFields.DecimalPlacesRelativeAxis, Description = "Decimal Places Relative Axis")]
		public int DecimalPlacesRelativeAxis { get; set; }

        /// <summary>
        /// K2151 - Tolerance(as Text)
        /// </summary>
		[QDasField(Name = CharacteristicFields.ToleranceText, Description = "Tolerance(as Text)")]
		public string? ToleranceText { get; set; }

        /// <summary>
        /// K2152 - Calculated Tolerance
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalculatedTolerance, Description = "Calculated Tolerance")]
		public float CalculatedTolerance { get; set; }

        /// <summary>
        /// K2160 - Batch Size
        /// </summary>
		[QDasField(Name = CharacteristicFields.BatchSize, Description = "Batch Size")]
		public int BatchSize { get; set; }

        /// <summary>
        /// K2161 - Re-work Cost
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReworkCost, Description = "Re-work Cost")]
		public float ReworkCost { get; set; }

        /// <summary>
        /// K2162 - Rejects Cost
        /// </summary>
		[QDasField(Name = CharacteristicFields.RejectsCost, Description = "Rejects Cost")]
		public float RejectsCost { get; set; }

        /// <summary>
        /// K2163 - Error Cost
        /// </summary>
		[QDasField(Name = CharacteristicFields.ErrorCost, Description = "Error Cost")]
		public float ErrorCost { get; set; }

        /// <summary>
        /// K2170 - Censoring Point In Time
        /// </summary>
		[QDasField(Name = CharacteristicFields.CensoringPointInTime, Description = "Censoring Point In Time")]
		public float CensoringPointInTime { get; set; }

        /// <summary>
        /// K2171 - Extrapolation
        /// </summary>
		[QDasField(Name = CharacteristicFields.Extrapolation, Description = "Extrapolation")]
		public float Extrapolation { get; set; }

        /// <summary>
        /// K2172 - Permitted Failure Rate
        /// </summary>
		[QDasField(Name = CharacteristicFields.PermittedFailureRate, Description = "Permitted Failure Rate")]
		public float PermittedFailureRate { get; set; }

        /// <summary>
        /// K2173 - Failure Free Time
        /// </summary>
		[QDasField(Name = CharacteristicFields.FailureFreeTime, Description = "Failure Free Time")]
		public float FailureFreeTime { get; set; }

        /// <summary>
        /// K2174 - Parts In The Field
        /// </summary>
		[QDasField(Name = CharacteristicFields.PartsInTheField, Description = "Parts In The Field")]
		public int PartsInTheField { get; set; }

        /// <summary>
        /// K2175 - Conditions For Frequency Sums
        /// </summary>
		[QDasField(Name = CharacteristicFields.ConditionsForFrequencySums, Description = "Conditions For Frequency Sums")]
		public int ConditionsForFrequencySums { get; set; }

        /// <summary>
        /// K2176 - Life Distance After Eckel
        /// </summary>
		[QDasField(Name = CharacteristicFields.LifeDistanceAfterEckel, Description = "Life Distance After Eckel")]
		public int LifeDistanceAfterEckel { get; set; }

        /// <summary>
        /// K2177 - Life time X2
        /// </summary>
		[QDasField(Name = CharacteristicFields.LifeTimeX1, Description = "Life time X2")]
		public float LifeTimeX1 { get; set; }

        /// <summary>
        /// K2178 - Life Time X2
        /// </summary>
		[QDasField(Name = CharacteristicFields.LifeTimeX2, Description = "Life Time X2")]
		public float LifeTimeX2 { get; set; }

        /// <summary>
        /// K2180 - Weibull Parameter B
        /// </summary>
		[QDasField(Name = CharacteristicFields.WeibullParameterB, Description = "Weibull Parameter B")]
		public float WeibullParameterB { get; set; }

        /// <summary>
        /// K2181 - Weibull Parameter T
        /// </summary>
		[QDasField(Name = CharacteristicFields.WeibullParameterT, Description = "Weibull Parameter T")]
		public float WeibullParameterT { get; set; }

        /// <summary>
        /// K2182 - Sum Probability(B(x1))
        /// </summary>
		[QDasField(Name = CharacteristicFields.SumProbability1, Description = "Sum Probability(B(x1))")]
		public float SumProbability1 { get; set; }

        /// <summary>
        /// K2183 - Sum Probability(B(x2))
        /// </summary>
		[QDasField(Name = CharacteristicFields.SumProbability2, Description = "Sum Probability(B(x2))")]
		public float SumProbability2 { get; set; }

        /// <summary>
        /// K2185 - Number Of Parts In The Field(For Eckel Method)
        /// </summary>
		[QDasField(Name = CharacteristicFields.PartsInTheFieldEckel, Description = "Number Of Parts In The Field(For Eckel Method)")]
		public int PartsInTheFieldEckel { get; set; }

        /// <summary>
        /// K2186 - Usage Time For Parts In The Field(For Eckel Method)
        /// </summary>
		[QDasField(Name = CharacteristicFields.UsageTimeEckel, Description = "Usage Time For Parts In The Field(For Eckel Method)")]
		public float UsageTimeEckel { get; set; }

        /// <summary>
        /// K2201 - Process Variation
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProcessVariation, Description = "Process Variation")]
		public float ProcessVariation { get; set; }

        /// <summary>
        /// K2202 - Evaluation Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.EvaluationType, Description = "Evaluation Type")]
		public int EvaluationType { get; set; }

        /// <summary>
        /// K2205 - Number of Parts
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfParts, Description = "Number of Parts")]
		public int NumberOfParts { get; set; }

        /// <summary>
        /// K2206 - Number of Devices
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfDevices, Description = "Number of Devices")]
		public int NumberOfDevices { get; set; }

        /// <summary>
        /// K2207 - Number Of Test Intervals
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfTestIntervals, Description = "Number Of Test Intervals")]
		public int NumberOfTestIntervals { get; set; }

        /// <summary>
        /// K2210 - Master Catalogue
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterCatalogue, Description = "Master Catalogue")]
		public int MasterCatalogue { get; set; }

        /// <summary>
        /// K2211 - Master Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterNumberText, Description = "Master Number Text")]
		public string? MasterNumbertext { get; set; }

        /// <summary>
        /// K2212 - Master Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterDescription, Description = "Master Description")]
		public string? MasterDescription { get; set; }

        /// <summary>
        /// K2213 - Master Actual Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterActualValue, Description = "Master Actual Value")]
		public float MasterActualValue { get; set; }

        /// <summary>
        /// K2214 - Master Temperature
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterTemperature, Description = "Master Temperature")]
		public float MasterTemperature { get; set; }

        /// <summary>
        /// K2215 - Master Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterNumber, Description = "Master Number")]
		public int MasterNumber { get; set; }

        /// <summary>
        /// K2216 - Master –Serial number
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterSerialNumber, Description = "Master –Serial number")]
		public string? MasterSerialnumber { get; set; }

        /// <summary>
        /// K2217 - Master Manufacturer
        /// </summary>
		[QDasField(Name = CharacteristicFields.MasterManufacturer, Description = "Master Manufacturer")]
		public string? MasterManufacturer { get; set; }

        /// <summary>
        /// K2220 - Number Of Operators
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfOperators, Description = "Number Of Operators")]
		public int NumberOfOperators { get; set; }

        /// <summary>
        /// K2221 - Number Of Trials
        /// </summary>
		[QDasField(Name = CharacteristicFields.NumberOfTrials, Description = "Number Of Trials")]
		public int NumberOfTrials { get; set; }

        /// <summary>
        /// K2222 - No. Of Reference Measurements
        /// </summary>
		[QDasField(Name = CharacteristicFields.NoOfReferenceMeasurements, Description = "No. Of Reference Measurements")]
		public int NoOfReferenceMeasurements { get; set; }

        /// <summary>
        /// K2225 - Determined Cg Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.DeterminedCgValue, Description = "Determined Cg Value")]
		public float DeterminedCgValue { get; set; }

        /// <summary>
        /// K2226 - Determined Cgk Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.DeterminedCgkValue, Description = "Determined Cgk Value")]
		public float DeterminedCgkValue { get; set; }

        /// <summary>
        /// K2227 - Deviation GC Type 3 – GC Type 1
        /// </summary>
		[QDasField(Name = CharacteristicFields.DeviationGcType3GcType1, Description = "Deviation GC Type 3 – GC Type 1")]
		public float DeviationGcType3GcType1 { get; set; }

        /// <summary>
        /// K2228 - Sg Type 1 - Stability
        /// </summary>
		[QDasField(Name = CharacteristicFields.SgType1Stability, Description = "Sg Type 1 - Stability")]
		public float SgType1Stability { get; set; }

        /// <summary>
        /// K2243 - Drawing File Name
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingFileName, Description = "Drawing File Name")]
		public string? DrawingFileName { get; set; }

        /// <summary>
        /// K2244 - Drawing Reference Point X
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingReferencePointX, Description = "Drawing Reference Point X")]
		public int DrawingReferencePointX { get; set; }

        /// <summary>
        /// K2245 - Drawing Reference Point Y
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingReferencePointY, Description = "Drawing Reference Point Y")]
		public int DrawingReferencePointY { get; set; }

        /// <summary>
        /// K2246 - Drawing Reference Point Z
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingReferencePointZ, Description = "Drawing Reference Point Z")]
		public int DrawingReferencePointZ { get; set; }

        /// <summary>
        /// K2261 - Reference Part Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartNumberString, Description = "Reference Part Number")]
		public string? ReferencePartNumberString { get; set; }

        /// <summary>
        /// K2262 - Reference Part Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartDescription, Description = "Reference Part Description")]
		public string? ReferencePartDescription { get; set; }

        /// <summary>
        /// K2263 - Reference Part Actual Value
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartActualValue, Description = "Reference Part Actual Value")]
		public float ReferencePartActualValue { get; set; }

        /// <summary>
        /// K2264 - Reference Part Temperature
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartTemperature, Description = "Reference Part Temperature")]
		public float ReferencePartTemperature { get; set; }

        /// <summary>
        /// K2265 - Reference Part Number (num)
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartNumber, Description = "Reference Part Number (num)")]
		public int ReferencePartNumber { get; set; }

        /// <summary>
        /// K2266 - Reference Part Serial Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferencePartSerialNumber, Description = "Reference Part Serial Number")]
		public string? ReferencePartSerialNumber { get; set; }

        /// <summary>
        /// K2281 - Calibration Part Number Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartNumberMiddleString, Description = "Calibration Part Number Middle")]
		public string? CalibrationPartNumberMiddleString { get; set; }

        /// <summary>
        /// K2282 - Calibration Part Description Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartDescriptionMiddle, Description = "Calibration Part Description Middle")]
		public string? CalibrationPartDescriptionMiddle { get; set; }

        /// <summary>
        /// K2283 - Calibration Part Actual Value Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartActualValueMiddle, Description = "Calibration Part Actual Value Middle")]
		public float CalibrationPartActualValueMiddle { get; set; }

        /// <summary>
        /// K2284 - Calibration Part Temperature Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartTemperatureMiddle, Description = "Calibration Part Temperature Middle")]
		public float CalibrationPartTemperatureMiddle { get; set; }

        /// <summary>
        /// K2285 - Calibration Part Number (num) Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartNumberMiddle, Description = "Calibration Part Number (num) Middle")]
		public int CalibrationPartNumberMiddle { get; set; }

        /// <summary>
        /// K2286 - Calibration Part Serial Number Middle
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationPartSerialNumberMiddle, Description = "Calibration Part Serial Number Middle")]
		public string? CalibrationPartSerialNumberMiddle { get; set; }

        /// <summary>
        /// K2301 - Machine Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.MachineNumberText, Description = "Machine Number Text")]
		public string? MachineNumberText { get; set; }

        /// <summary>
        /// K2302 - Machine Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.MachineDescription, Description = "Machine Description")]
		public string? MachineDescription { get; set; }

        /// <summary>
        /// K2303 - Department / Cost Centre
        /// </summary>
		[QDasField(Name = CharacteristicFields.DepartmentCostCentre, Description = "Department / Cost Centre")]
		public string? DepartmentCostCentre { get; set; }

        /// <summary>
        /// K2304 - Machine Location
        /// </summary>
		[QDasField(Name = CharacteristicFields.MachineLocation, Description = "Machine Location")]
		public string? MachineLocation { get; set; }

        /// <summary>
        /// K2305 - Machine Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.MachineNumber, Description = "Machine Number")]
		public int MachineNumber { get; set; }

        /// <summary>
        /// K2306 - Area / Plant Sector
        /// </summary>
		[QDasField(Name = CharacteristicFields.AreaPlantSector, Description = "Area / Plant Sector")]
		public string? AreaPlantSector { get; set; }

        /// <summary>
        /// K2307 - PTM Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.PtmNumber, Description = "PTM Number")]
		public string? PtmNumber { get; set; }

        /// <summary>
        /// K2311 - Production Type Text(Operation)
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProductionTypeTextOperation, Description = "Production Type Text(Operation)")]
		public string? ProductionTypeTextOperation { get; set; }

        /// <summary>
        /// K2312 - Production Type Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProductionTypeDescription, Description = "Production Type Description")]
		public string? ProductionTypeDescription { get; set; }

        /// <summary>
        /// K2313 - Production Type Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProductionTypeNumber, Description = "Production Type Number")]
		public int ProductionTypeNumber { get; set; }

        /// <summary>
        /// K2320 - Contract Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.ContractNumber, Description = "Contract Number")]
		public string? ContractNumber { get; set; }

        /// <summary>
        /// K2321 - Contractor Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.ContractorNumberText, Description = "Contractor Number Text")]
		public string? ContractorNumberText { get; set; }

        /// <summary>
        /// K2322 - Contractor Name
        /// </summary>
		[QDasField(Name = CharacteristicFields.ContractorName, Description = "Contractor Name")]
		public string? ContractorName { get; set; }

        /// <summary>
        /// K2323 - Contractor Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.ContractorNumber, Description = "Contractor Number")]
		public int ContractorNumber { get; set; }

        /// <summary>
        /// K2331 - Work Piece Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.WorkPieceNumberText, Description = "Work Piece Number Text")]
		public string? WorkPieceNumberText { get; set; }

        /// <summary>
        /// K2332 - Work Piece Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.WorkPieceDescription, Description = "Work Piece Description")]
		public string? WorkPieceDescription { get; set; }

        /// <summary>
        /// K2333 - Work Piece Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.WorkPieceNumber, Description = "Work Piece Number")]
		public int WorkPieceNumber { get; set; }

        /// <summary>
        /// K2341 - Test Plan Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestPlanNumberText, Description = "Test Plan Number Text")]
		public string? TestPlanNumberText { get; set; }

        /// <summary>
        /// K2342 - Test Plan Name
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestPlanName, Description = "Test Plan Name")]
		public string? TestPlanName { get; set; }

        /// <summary>
        /// K2343 - Test Plan Creation Date
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestPlanCreationDate, Description = "Test Plan Creation Date")]
		public DateTime TestPlanCreationDate { get; set; }

        /// <summary>
        /// K2344 - Test Plan Creator
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestPlanCreator, Description = "Test Plan Creator")]
		public string? TestPlanCreator { get; set; }

        /// <summary>
        /// K2401 - Gage Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageNumberText, Description = "Gage Number Text")]
		public string? GageNumberText { get; set; }

        /// <summary>
        /// K2402 - Gage Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageDescription, Description = "Gage Description")]
		public string? GageDescription { get; set; }

        /// <summary>
        /// K2403 - Gage Group
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageGroup, Description = "Gage Group")]
		public string? GageGroup { get; set; }

        /// <summary>
        /// K2404 - Gage Resolution
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageResolution, Description = "Gage Resolution")]
		public float GageResolution { get; set; }

        /// <summary>
        /// K2405 - Gage Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageNumber, Description = "Gage Number")]
		public int GageNumber { get; set; }

        /// <summary>
        /// K2406 - Gage Manufacturer
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageManufacturer, Description = "Gage Manufacturer")]
		public string? GageManufacturer { get; set; }

        /// <summary>
        /// K2407 - SPC Device Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.SpcDeviceNumber, Description = "SPC Device Number")]
		public string? SpcDeviceNumber { get; set; }

        /// <summary>
        /// K2408 - SPC Device Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.SpcDeviceDescription, Description = "SPC Device Description")]
		public string? SpcDeviceDescription { get; set; }

        /// <summary>
        /// K2409 - SPC Device Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.SpcDeviceType, Description = "SPC Device Type")]
		public string? SpcDeviceType { get; set; }

        /// <summary>
        /// K2410 - Test Location
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestLocation, Description = "Test Location")]
		public string? TestLocation { get; set; }

        /// <summary>
        /// K2411 - Test Begin
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestBegin, Description = "Test Begin")]
		public DateTime TestBegin { get; set; }

        /// <summary>
        /// K2412 - Test End
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestEnd, Description = "Test End")]
		public DateTime TestEnd { get; set; }

        /// <summary>
        /// K2413 - Gage Graphic
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageGraphic, Description = "Gage Graphic")]
		public string? GageGraphic { get; set; }

        /// <summary>
        /// K2415 - Gage Serial Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.GageSerialNumber, Description = "Gage Serial Number")]
		public string? GageSerialNumber { get; set; }

        /// <summary>
        /// K2416 - Display Device
        /// </summary>
		[QDasField(Name = CharacteristicFields.DisplayDevice, Description = "Display Device")]
		public string? DisplayDevice { get; set; }

        /// <summary>
        /// K2421 - Operator Number Text
        /// </summary>
		[QDasField(Name = CharacteristicFields.OperatorNumberText, Description = "Operator Number Text")]
		public string? OperatorNumberText { get; set; }

        /// <summary>
        /// K2422 - Operator Name
        /// </summary>
		[QDasField(Name = CharacteristicFields.OperatorName, Description = "Operator Name")]
		public string? OperatorName { get; set; }

        /// <summary>
        /// K2423 - Operator Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.OperatorNumber, Description = "Operator Number")]
		public int OperatorNumber { get; set; }

        /// <summary>
        /// K2430 - Sampling Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.SamplingType, Description = "Sampling Type")]
		public int SamplingType { get; set; }

        /// <summary>
        /// K2432 - Individual Value Output
        /// </summary>
		[QDasField(Name = CharacteristicFields.IndividualValueOutput, Description = "Individual Value Output")]
		public int IndividualValueOutput { get; set; }

        /// <summary>
        /// K2434 - Proof of Process Capability
        /// </summary>
		[QDasField(Name = CharacteristicFields.ProofOfProcessCapability, Description = "Proof of Process Capability")]
		public int ProofOfProcessCapability { get; set; }

        /// <summary>
        /// K2436 - Test Frequency
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestFrequency, Description = "Test Frequency")]
		public string? TestFrequency { get; set; }

        /// <summary>
        /// K2438 - Quantity Tested
        /// </summary>
		[QDasField(Name = CharacteristicFields.QuantityTested, Description = "Quantity Tested")]
		public string? QuantityTested { get; set; }

        /// <summary>
        /// K2440 - Assembly Component
        /// </summary>
		[QDasField(Name = CharacteristicFields.AssemblyComponent, Description = "Assembly Component")]
		public string? AssemblyComponent { get; set; }

        /// <summary>
        /// K2442 - Assembly Component Mass
        /// </summary>
		[QDasField(Name = CharacteristicFields.AssemblyComponentMass, Description = "Assembly Component Mass")]
		public string? AssemblyComponentMass { get; set; }

        /// <summary>
        /// K2444 - Assembly Component Material
        /// </summary>
		[QDasField(Name = CharacteristicFields.AssemblyComponentMaterial, Description = "Assembly Component Material")]
		public string? AssemblyComponentMaterial { get; set; }

        /// <summary>
        /// K2446 - Supplier’s Product Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.SuppliersProductDescription, Description = "Supplier’s Product Description")]
		public string? SuppliersProductDescription { get; set; }

        /// <summary>
        /// K2448 - Assembly Component Manufacturer
        /// </summary>
		[QDasField(Name = CharacteristicFields.AssemblyComponentManufacturer, Description = "Assembly Component Manufacturer")]
		public string? AssemblyComponentManufacturer { get; set; }

        /// <summary>
        /// K2501 - Dimension Attribute
        /// </summary>
		[QDasField(Name = CharacteristicFields.DimensionAttribute, Description = "Dimension Attribute")]
		public int DimensionAttribute { get; set; }

        /// <summary>
        /// K2502 - Tolerance Display Format
        /// </summary>
		[QDasField(Name = CharacteristicFields.ToleranceDisplayFormat, Description = "Tolerance Display Format")]
		public int ToleranceDisplayFormat { get; set; }

        /// <summary>
        /// K2503 - Dimension Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.DimensionType, Description = "Dimension Type")]
		public int DimensionType { get; set; }

        /// <summary>
        /// K2504 - Drawing Change Status
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingChangeStatus, Description = "Drawing Change Status")]
		public int DrawingChangeStatus { get; set; }

        /// <summary>
        /// K2505 - View Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.ViewDescription, Description = "View Description")]
		public string? ViewDescription { get; set; }

        /// <summary>
        /// K2506 - Sheet Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.SheetNumber, Description = "Sheet Number")]
		public int SheetNumber { get; set; }

        /// <summary>
        /// K2507 - Drawing Field Character
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingFieldCharacter, Description = "Drawing Field Character")]
		public string? DrawingFieldCharacter { get; set; }

        /// <summary>
        /// K2508 - Drawing Field Number
        /// </summary>
		[QDasField(Name = CharacteristicFields.DrawingFieldNumber, Description = "Drawing Field Number")]
		public int DrawingFieldNumber { get; set; }

        /// <summary>
        /// K2509 - Sheet Description
        /// </summary>
		[QDasField(Name = CharacteristicFields.SheetDescription, Description = "Sheet Description")]
		public string? SheetDescription { get; set; }

        /// <summary>
        /// K2511 - Reference 1
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference1, Description = "Reference 1")]
		public string? Reference1 { get; set; }

        /// <summary>
        /// K2512 - Reference 2
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference2, Description = "Reference 2")]
		public string? Reference2 { get; set; }

        /// <summary>
        /// K2513 - Reference 3
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference3, Description = "Reference 3")]
		public string? Reference3 { get; set; }

        /// <summary>
        /// K2514 - Reference 4
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference4, Description = "Reference 4")]
		public string? Reference4 { get; set; }

        /// <summary>
        /// K2515 - Reference 5
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference5, Description = "Reference 5")]
		public string? Reference5 { get; set; }

        /// <summary>
        /// K2516 - Reference 6
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference6, Description = "Reference 6")]
		public string? Reference6 { get; set; }

        /// <summary>
        /// K2517 - Reference 7
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference7, Description = "Reference 7")]
		public string? Reference7 { get; set; }

        /// <summary>
        /// K2518 - Reference 8
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference8, Description = "Reference 8")]
		public string? Reference8 { get; set; }

        /// <summary>
        /// K2519 - Reference 9
        /// </summary>
		[QDasField(Name = CharacteristicFields.Reference9, Description = "Reference 9")]
		public string? Reference9 { get; set; }

        /// <summary>
        /// K2520 - Reference System
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferenceSystem, Description = "Reference System")]
		public string? ReferenceSystem { get; set; }

        /// <summary>
        /// K2521 - Reference X Direction
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferenceXDirection, Description = "Reference X Direction")]
		public float ReferenceXDirection { get; set; }

        /// <summary>
        /// K2522 - Reference Y Direction
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferenceYDirection, Description = "Reference Y Direction")]
		public float ReferenceYDirection { get; set; }

        /// <summary>
        /// K2523 - Reference Z Direction
        /// </summary>
		[QDasField(Name = CharacteristicFields.ReferenceZDirection, Description = "Reference Z Direction")]
		public float ReferenceZDirection { get; set; }

        /// <summary>
        /// K2524 - CAD Internal Reference
        /// </summary>
		[QDasField(Name = CharacteristicFields.CadInternalReference, Description = "CAD Internal Reference")]
		public string? CadInternalReference { get; set; }

        /// <summary>
        /// K2525 - Rotation Matrix
        /// </summary>
		[QDasField(Name = CharacteristicFields.RotationMatrix, Description = "Rotation Matrix")]
		public string? RotationMatrix { get; set; }

        /// <summary>
        /// K2526 - CAD Detail
        /// </summary>
		[QDasField(Name = CharacteristicFields.CadDetail, Description = "CAD Detail")]
		public string? CadDetail { get; set; }

        /// <summary>
        /// K2630 - Calibration Uncertainty
        /// </summary>
		[QDasField(Name = CharacteristicFields.CalibrationUncertainty, Description = "Calibration Uncertainty")]
		public string? CalibrationUncertainty { get; set; }

        /// <summary>
        /// K2646 - Component Type
        /// </summary>
		[QDasField(Name = CharacteristicFields.ComponentType, Description = "Component Type")]
		public int ComponentType { get; set; }

        /// <summary>
        /// K2654 - VDA 5 Version
        /// </summary>
		[QDasField(Name = CharacteristicFields.Vda5Version, Description = "VDA 5 Version")]
		public int Vda5Version { get; set; }

        /// <summary>
        /// K2800 - User Field Description 1
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription1, Description = "User Field Description 1")]
		public string? UserFieldDescription1 { get; set; }

        /// <summary>
        /// K2801 - User Field Type 1
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType1, Description = "User Field Type 1")]
		public string? UserFieldType1 { get; set; }

        /// <summary>
        /// K2802 - User Field Contents 1
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents1, Description = "User Field Contents 1")]
		public string? UserFieldContents1 { get; set; }

        /// <summary>
        /// K2810 - User Field Description 2
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription2, Description = "User Field Description 2")]
		public string? UserFieldDescription2 { get; set; }

        /// <summary>
        /// K2811 - User Field Type 2
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType2, Description = "User Field Type 2")]
		public string? UserFieldType2 { get; set; }

        /// <summary>
        /// K2812 - User Field Contents 2
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents2, Description = "User Field Contents 2")]
		public string? UserFieldContents2 { get; set; }

        /// <summary>
        /// K2820 - User Field Description 3
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription3, Description = "User Field Description 3")]
		public string? UserFieldDescription3 { get; set; }

        /// <summary>
        /// K2821 - User Field Type 3
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType3, Description = "User Field Type 3")]
		public string? UserFieldType3 { get; set; }

        /// <summary>
        /// K2822 - User Field Contents 3
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents3, Description = "User Field Contents 3")]
		public string? UserFieldContents3 { get; set; }

        /// <summary>
        /// K2830 - User Field Description 4
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription4, Description = "User Field Description 4")]
		public string? UserFieldDescription4 { get; set; }

        /// <summary>
        /// K2831 - User Field Type 4
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType4, Description = "User Field Type 4")]
		public string? UserFieldType4 { get; set; }

        /// <summary>
        /// K2832 - User Field Contents 4
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents4, Description = "User Field Contents 4")]
		public string? UserFieldContents4 { get; set; }

        /// <summary>
        /// K2840 - User Field Description 5
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription5, Description = "User Field Description 5")]
		public string? UserFieldDescription5 { get; set; }

        /// <summary>
        /// K2841 - User Field Type 5
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType5, Description = "User Field Type 5")]
		public string? UserFieldType5 { get; set; }

        /// <summary>
        /// K2842 - User Field Contents 5
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents5, Description = "User Field Contents 5")]
		public string? UserFieldContents5 { get; set; }

        /// <summary>
        /// K2850 - User Field Description 6
        /// </summary>
			[QDasField(Name = CharacteristicFields.UserFieldDescription6, Description = "User Field Description 6")]
		public string? UserFieldDescription6 { get; set; }

        /// <summary>
        /// K2851 - User Field Type 6
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType6, Description = "User Field Type 6")]
		public string? UserFieldType6 { get; set; }

        /// <summary>
        /// K2852 - User Field Contents 6
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents6, Description = "User Field Contents 6")]
		public string? UserFieldContents6 { get; set; }

        /// <summary>
        /// K2860 - User Field Description 7
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription7, Description = "User Field Description 7")]
		public string? UserFieldDescription7 { get; set; }

        /// <summary>
        /// K2861 - User Field Type 7
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType7, Description = "User Field Type 7")]
		public string? UserFieldType7 { get; set; }

        /// <summary>
        /// K2862 - User Field Contents 7
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents7, Description = "User Field Contents 7")]
		public string? UserFieldContents7 { get; set; }

        /// <summary>
        /// K2870 - User Field Description 8
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription8, Description = "User Field Description 8")]
		public string? UserFieldDescription8 { get; set; }

        /// <summary>
        /// K2871 - User Field Type 8
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType8, Description = "User Field Type 8")]
		public string? UserFieldType8 { get; set; }

        /// <summary>
        /// K2872 - User Field Contents 8
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents8, Description = "User Field Contents 8")]
		public string? UserFieldContents8 { get; set; }

        /// <summary>
        /// K2880 - User Field Description 9
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription9, Description = "User Field Description 9")]
		public string? UserFieldDescription9 { get; set; }

        /// <summary>
        /// K2881 - User Field Type 9
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType9, Description = "User Field Type 9")]
		public string? UserFieldType9 { get; set; }

        /// <summary>
        /// K2882 - User Field Contents 9
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents9, Description = "User Field Contents 9")]
		public string? UserFieldContents9 { get; set; }

        /// <summary>
        /// K2890 - User Field Description 10
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldDescription10, Description = "User Field Description 10")]
		public string? UserFieldDescription10 { get; set; }

        /// <summary>
        /// K2891 - User Field Type 10
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldType10, Description = "User Field Type 10")]
		public string? UserFieldType10 { get; set; }

        /// <summary>
        /// K2892 - User Field Contents 10
        /// </summary>
		[QDasField(Name = CharacteristicFields.UserFieldContents10, Description = "User Field Contents 10")]
		public string? UserFieldContents10 { get; set; }

        /// <summary>
        /// K2900 - Remark
        /// </summary>
		[QDasField(Name = CharacteristicFields.Remark, Description = "Remark")]
		public string? Remark { get; set; }

        /// <summary>
        /// K2901 - Test Conditions
        /// </summary>
		[QDasField(Name = CharacteristicFields.TestConditions, Description = "Test Conditions")]
		public string? TestConditions { get; set; }

        /// <summary>
        /// K2997 - Characteristic GUID
        /// </summary>
		[QDasField(Name = CharacteristicFields.CharacteristicGuid, Description = "Characteristic GUID")]
		public Guid CharacteristicGuid { get; set; }
	}
}