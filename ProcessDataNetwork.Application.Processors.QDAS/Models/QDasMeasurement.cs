using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Fields;

namespace ProcessDataNetwork.Application.Processors.QDAS.Models
{
	public class QDasMeasurement
	{
		/// <summary>
		/// K0001 - Value
		/// </summary>
		[QDasField(Name = MeasurementFields.Value, Description = "Value", IsInternallyMapped = true, InternalMDescription = "Expanded from Parameter.Values[]")]
		public float? Value { get; set; }

		/// <summary>
		/// K0002 - Attribute
		/// </summary>
		[QDasField(Name = MeasurementFields.Attribute, Description = "Attribute")]
		public int Attribute { get; set; }

		/// <summary>
		/// K0004 - Date Time
		/// </summary>
		[QDasField(Name = MeasurementFields.DateTime, Description = "Date Time" , IsInternallyMapped = true, InternalMDescription = "Expanded from Parameter.Timestamps[]")]
		public DateTime DateTime { get; set; }

		/// <summary>
		/// K0005 - Events
		/// </summary>
		[QDasField(Name = MeasurementFields.Events, Description = "Events")]
		public string? Events { get; set; }

		/// <summary>
		/// K0006 - Batch Number
		/// </summary>
		[QDasField(Name = MeasurementFields.BatchNumber, Description = "Batch Number")]
		public string? BatchNumber { get; set; }

		/// <summary>
		/// K0007 - Cavity Number / Spindle Number
		/// </summary>
		[QDasField(Name = MeasurementFields.SpindleNumber, Description = "Cavity Number / Spindle Number")]
		public int SpindleNumber { get; set; }

		/// <summary>
		/// K0008 - Operator Number
		/// </summary>
		[QDasField(Name = MeasurementFields.OperatorNumber, Description = "Operator Number")]
		public string? OperatorNumber { get; set; }

		/// <summary>
		/// K0009 - Text
		/// </summary>
		[QDasField(Name = MeasurementFields.Text, Description = "Text")]
		public string? Text { get; set; }

		/// <summary>
		/// K0010 - Machine Number
		/// </summary>
		[QDasField(Name = MeasurementFields.MachineNumber, Description = "Machine Number", IsCatalogField = true)]
		public string? MachineNumber { get; set; }

		/// <summary>
		/// K0011 - Process Parameter
		/// </summary>
		[QDasField(Name = MeasurementFields.ProcessParameter, Description = "Process Parameter")]
		public string? ProcessParameter { get; set; }

		/// <summary>
		/// K0012 - Gage Number
		/// </summary>
		[QDasField(Name = MeasurementFields.GageNumber, Description = "Gage Number")]
		public int GageNumber { get; set; }

		/// <summary>
		/// K0014 - Part Ident
		/// </summary>
		[QDasField(Name = MeasurementFields.PartIdent, Description = "Part Ident")]
		public string? PartIdent { get; set; }

		/// <summary>
		/// K0015 - Reason For Test
		/// </summary>
		[QDasField(Name = MeasurementFields.ReasonForTest, Description = "Reason For Test")]
		public int ReasonForTest { get; set; }

		/// <summary>
		/// K0016 - Production Number
		/// </summary>
		[QDasField(Name = MeasurementFields.ProductionNumber, Description = "Production Number")]
		public string? ProductionNumber { get; set; }

		/// <summary>
		/// K0017 - Work Piece Fixture Number
		/// </summary>
		[QDasField(Name = MeasurementFields.WorkPieceFixtureNumber, Description = "Work Piece Fixture Number")]
		public string? WorkPieceFixtureNumber { get; set; }

		/// <summary>
		/// K0020 - Subgroup Size
		/// </summary>
		[QDasField(Name = MeasurementFields.SubgroupSize, Description = "Subgroup Size")]
		public int SubgroupSize { get; set; }

		/// <summary>
		/// K0021 - Number Of Errors
		/// </summary>
		[QDasField(Name = MeasurementFields.NumberOfErrors, Description = "Number Of Errors")]
		public int NumberOfErrors { get; set; }

		/// <summary>
		/// K0053 - Order Number
		/// </summary>
		[QDasField(Name = MeasurementFields.OrderNumber, Description = "Order Number")]
		public string? OrderNumber { get; set; }

		/// <summary>
		/// K0097 - Values Guid
		/// </summary>
		[QDasField(Name = MeasurementFields.ValuesGuid, Description = "Values Guid")]
		public Guid ValuesGuid { get; set; }
	}
}