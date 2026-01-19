using ProcessDataNetwork.Application.Processors.QDAS.Models.Attributes;
using ProcessDataNetwork.Application.Processors.QDAS.Models.Fields;

namespace ProcessDataNetwork.Application.Processors.QDAS.Models
{
	public class QDasPart
	{
		public IList<QDasCharacteristic> Characteristics { get; set; } = [];

		/// <summary>
		/// K1001 - Part number
		/// </summary>
		[QDasField(Name = PartFields.Number, Description = "Part number", IsRequired = true)]
		public string? Number { get; set; }

		/// <summary>
		/// K1002 - Part description
		/// </summary>
		[QDasField(Name = PartFields.Description, Description = "Part description")]
		public string? Description { get; set; }

		/// <summary>
		/// K1003 - Part abbreviation
		/// </summary>
		[QDasField(Name = PartFields.Abbreviation, Description = "Part abbreviation")]
		public string? Abbreviation { get; set; }

		/// <summary>
		/// K1004 - Part Amendment status
		/// </summary>
		[QDasField(Name = PartFields.AmendmentStatus, Description = "Part Amendment status")]
		public string? AmendmentStatus { get; set; }

		/// <summary>
		/// K1005 - Product
		/// </summary>
		[QDasField(Name = PartFields.Product, Description = "Product")]
		public string? Product { get; set; }

		/// <summary>
		/// K1007 - Part number - short description
		/// </summary>
		[QDasField(Name = PartFields.NumberShort, Description = "Part number - short description")]
		public string? NumberShort { get; set; }

		/// <summary>
		/// K1008 - Part type
		/// </summary>
		[QDasField(Name = PartFields.Type, Description = "Part type")]
		public string? Type { get; set; }

		/// <summary>
		/// K1009 - Part Code
		/// </summary>
		[QDasField(Name = PartFields.Code, Description = "Part Code")]
		public string? Code { get; set; }

		/// <summary>
		/// K1010 - Control Item
		/// </summary>
		[QDasField(Name = PartFields.ControlItem, Description = "Control Item")]
		public int ControlItem { get; set; }

		/// <summary>
		/// K1011 - Version
		/// </summary>
		[QDasField(Name = PartFields.Version, Description = "Version")]
		public string? Version { get; set; }

		/// <summary>
		/// K1012 - ID Number Annex
		/// </summary>
		[QDasField(Name = PartFields.AnnexId, Description = "ID Number Annex")]
		public string? AnnexId { get; set; }

		/// <summary>
		/// K1013 - ID Number Index
		/// </summary>
		[QDasField(Name = PartFields.IndexId, Description = "ID Number Index")]
		public string? IndexId { get; set; }

		/// <summary>
		/// K1014 - Part Ident
		/// </summary>
		[QDasField(Name = PartFields.Ident, Description = "Part Ident")]
		public string? Ident { get; set; }

		/// <summary>
		/// K1015 - Type Of test
		/// </summary>
		[QDasField(Name = PartFields.TypeOfTest, Description = "Type Of test")]
		public int TypeOfTest { get; set; }

		/// <summary>
		/// K1016 - Assembly Part
		/// </summary>
		[QDasField(Name = PartFields.AssemblyPart, Description = "Assembly Part")]
		public string? AssemblyPart { get; set; }

		/// <summary>
		/// K1017 - Test Plan Status
		/// </summary>
		[QDasField(Name = PartFields.TestPlanStatus, Description = "Test Plan Status")]
		public int TestPlanStatus { get; set; }

		/// <summary>
		/// K1020 - Manufacturer Catalogue
		/// </summary>
		[QDasField(Name = PartFields.ManufacturerCatalogue, Description = "Manufacturer Catalogue")]
		public int ManufacturerCatalogue { get; set; }

		/// <summary>
		/// K1021 - Manufacturer Number Text
		/// </summary>
		[QDasField(Name = PartFields.ManufacturerNumberText, Description = "Manufacturer Number Text")]
		public string? ManufacturerNumberText { get; set; }

		/// <summary>
		/// K1022 - Manufacturer description
		/// </summary>
		[QDasField(Name = PartFields.ManufacturerDescription, Description = "Manufacturer description")]
		public string? ManufacturerDescription { get; set; }

		/// <summary>
		/// K1023 - Manufacturer number
		/// </summary>
		[QDasField(Name = PartFields.ManufacturerNumber, Description = "Manufacturer number")]
		public int ManufacturerNumber { get; set; }

		/// <summary>
		/// K1030 - Material Catalogue
		/// </summary>
		[QDasField(Name = PartFields.MaterialCatalogue, Description = "Material Catalogue")]
		public int MaterialCatalogue { get; set; }

		/// <summary>
		/// K1031 - Material Number Text
		/// </summary>
		[QDasField(Name = PartFields.MaterialNumberText, Description = "Material Number Text")]
		public string? MaterialNumberText { get; set; }

		/// <summary>
		/// K1032 - Material Description
		/// </summary>
		[QDasField(Name = PartFields.MaterialDescription, Description = "Material Description")]
		public string? MaterialDescription { get; set; }

		/// <summary>
		/// K1033 - Material Number
		/// </summary>
		[QDasField(Name = PartFields.MaterialNumber, Description = "Material Number")]
		public int MaterialNumber { get; set; }

		/// <summary>
		/// K1040 - Drawing Catalogue
		/// </summary>
		[QDasField(Name = PartFields.DrawingCatalogue, Description = "Drawing Catalogue")]
		public int DrawingCatalogue { get; set; }

		/// <summary>
		/// K1041 - Drawing Number Text
		/// </summary>
		[QDasField(Name = PartFields.DrawingNumberText, Description = "Drawing Number Text")]
		public string? DrawingNumberText { get; set; }

		/// <summary>
		/// K1042 - Drawing Amendment
		/// </summary>
		[QDasField(Name = PartFields.DrawingAmendment, Description = "Drawing Amendment")]
		public string? DrawingAmendment { get; set; }

		/// <summary>
		/// K1043 - Drawing Index
		/// </summary>
		[QDasField(Name = PartFields.DrawingIndex, Description = "Drawing Index")]
		public string? DrawingIndex { get; set; }

		/// <summary>
		/// K1044 - Drawing Number
		/// </summary>
		[QDasField(Name = PartFields.DrawingNumber, Description = "Drawing Number")]
		public int DrawingNumber { get; set; }

		/// <summary>
		/// K1045 - Drawing Validity Date
		/// </summary>
		[QDasField(Name = PartFields.DrawingValidityDate, Description = "Drawing Validity Date")]
		public DateTime DrawingValidityDate { get; set; }

		/// <summary>
		/// K1046 - Drawing Description
		/// </summary>
		[QDasField(Name = PartFields.DrawingDescription, Description = "Drawing Description")]
		public string? DrawingDescription { get; set; }

		/// <summary>
		/// K1047 - Basic Drawing Number
		/// </summary>
		[QDasField(Name = PartFields.BasicDrawingNumber, Description = "Basic Drawing Number")]
		public string? BasicDrawingNumber { get; set; }

		/// <summary>
		/// K1048 - CAD Drawing File Name
		/// </summary>
		[QDasField(Name = PartFields.CadDrawingFileName, Description = "CAD Drawing File Name")]
		public string? CadDrawingFileName { get; set; }

		/// <summary>
		/// K1050 - Contractor Catalogue
		/// </summary>
		[QDasField(Name = PartFields.ContractorCatalogue, Description = "Contractor Catalogue")]
		public int ContractorCatalogue { get; set; }

		/// <summary>
		/// K1051 - Contractor Number Text
		/// </summary>
		[QDasField(Name = PartFields.ContractorNumberText, Description = "Contractor Number Text")]
		public string? ContractorNumberText { get; set; }

		/// <summary>
		/// K1052 - Contractor Description
		/// </summary>
		[QDasField(Name = PartFields.ContractorDescription, Description = "Contractor Description")]
		public string? ContractorDescription { get; set; }

		/// <summary>
		/// K1053 - Contract
		/// </summary>
		[QDasField(Name = PartFields.Contract, Description = "Contract")]
		public string? Contract { get; set; }

		/// <summary>
		/// K1054 - Contractor Number
		/// </summary>
		[QDasField(Name = PartFields.ContractorNumber, Description = "Contractor Number")]
		public int ContractorNumber { get; set; }

		/// <summary>
		/// K1060 - Customer Catalogue
		/// </summary>
		[QDasField(Name = PartFields.CustomerCatalogue, Description = "Customer Catalogue")]
		public int CustomerCatalogue { get; set; }

		/// <summary>
		/// K1061 - Customer Number Text
		/// </summary>
		[QDasField(Name = PartFields.CustomerNumberText, Description = "Customer Number Text")]
		public string? CustomerNumberText { get; set; }

		/// <summary>
		/// K1062 - Customer Description
		/// </summary>
		[QDasField(Name = PartFields.CustomerDescription, Description = "Customer Description")]
		public string? CustomerDescription { get; set; }

		/// <summary>
		/// K1063 - Customer Number
		/// </summary>
		[QDasField(Name = PartFields.CustomerNumber, Description = "Customer Number")]
		public int CustomerNumber { get; set; }

		/// <summary>
		/// K1070 - Supplier Catalogue
		/// </summary>
		[QDasField(Name = PartFields.SupplierCatalogue, Description = "Supplier Catalogue")]
		public int SupplierCatalogue { get; set; }

		/// <summary>
		/// K1071 - Supplier Number Text
		/// </summary>
		[QDasField(Name = PartFields.SupplierNumberText, Description = "Supplier Number Text")]
		public string? SupplierNumberText { get; set; }

		/// <summary>
		/// K1072 - Supplier Description
		/// </summary>
		[QDasField(Name = PartFields.SupplierDescription, Description = "Supplier Description")]
		public string? SupplierDescription { get; set; }

		/// <summary>
		/// K1073 - Supplier Number
		/// </summary>
		[QDasField(Name = PartFields.SupplierNumber, Description = "Supplier Number")]
		public int SupplierNumber { get; set; }

		/// <summary>
		/// K1080 - Machine Catalogue
		/// </summary>
		[QDasField(Name = PartFields.MachineCatalogue, Description = "Machine Catalogue")]
		public int MachineCatalogue { get; set; }

		/// <summary>
		/// K1081 - Machine Number Text
		/// </summary>
		[QDasField(Name = PartFields.MachineNumberText, Description = "Machine Number Text")]
		public string? MachineNumberText { get; set; }

		/// <summary>
		/// K1082 - Machine Description
		/// </summary>
		[QDasField(Name = PartFields.MachineDescription, Description = "Machine Description")]
		public string? MachineDescription { get; set; }

		/// <summary>
		/// K1083 - Machine Number
		/// </summary>
		[QDasField(Name = PartFields.MachineNumber, Description = "Machine Number")]
		public int MachineNumber { get; set; }

		/// <summary>
		/// K1085 - Machine Location
		/// </summary>
		[QDasField(Name = PartFields.MachineLocation, Description = "Machine Location")]
		public string? MachineLocation { get; set; }

		/// <summary>
		/// K1086 - Work Cycle / Operation
		/// </summary>
		[QDasField(Name = PartFields.WorkCycleOperation, Description = "Work Cycle / Operation")]
		public string? WorkCycleOperation { get; set; }

		/// <summary>
		/// K1087 - Work Cycle Description
		/// </summary>
		[QDasField(Name = PartFields.WorkCycleDescription, Description = "Work Cycle Description")]
		public string? WorkCycleDescription { get; set; }

		/// <summary>
		/// K1091 - Line Number
		/// </summary>
		[QDasField(Name = PartFields.LineNumber, Description = "Line Number")]
		public string? LineNumber { get; set; }

		/// <summary>
		/// K1092 - Line Description
		/// </summary>
		[QDasField(Name = PartFields.LineDescription, Description = "Line Description")]
		public string? LineDescription { get; set; }

		/// <summary>
		/// K1100 - Area / Plant sector
		/// </summary>
		[QDasField(Name = PartFields.AreaPlantSector, Description = "Area / Plant sector")]
		public string? AreaPlantSector { get; set; }

		/// <summary>
		/// K1101 - Department
		/// </summary>
		[QDasField(Name = PartFields.Department, Description = "Department")]
		public string? Department { get; set; }

		/// <summary>
		/// K1102 - Workshop
		/// </summary>
		[QDasField(Name = PartFields.Workshop, Description = "Workshop")]
		public string? Workshop { get; set; }

		/// <summary>
		/// K1103 - Cost Centre
		/// </summary>
		[QDasField(Name = PartFields.CostCentre, Description = "Cost Centre")]
		public string? CostCentre { get; set; }

		/// <summary>
		/// K1104 - Shift
		/// </summary>
		[QDasField(Name = PartFields.Shift, Description = "Shift")]
		public string? Shift { get; set; }

		/// <summary>
		/// K1105 - Division Number
		/// </summary>
		[QDasField(Name = PartFields.DivisionNumber, Description = "Division Number")]
		public string? DivisionNumber { get; set; }

		/// <summary>
		/// K1106 - Department Number
		/// </summary>
		[QDasField(Name = PartFields.DepartmentNumber, Description = "Department Number")]
		public string? DepartmentNumber { get; set; }

		/// <summary>
		/// K1107 - Workshop Number
		/// </summary>
		[QDasField(Name = PartFields.WorkshopNumber, Description = "Workshop Number")]
		public string? WorkshopNumber { get; set; }

		/// <summary>
		/// K1108 - Cost Centre Number
		/// </summary>
		[QDasField(Name = PartFields.CostCentreNumber, Description = "Cost Centre Number")]
		public string? CostCentreNumber { get; set; }

		/// <summary>
		/// K1110 - Order Number
		/// </summary>
		[QDasField(Name = PartFields.OrderNumber, Description = "Order Number")]
		public string? OrderNumber { get; set; }

		/// <summary>
		/// K1111 - Goods Received Number
		/// </summary>
		[QDasField(Name = PartFields.GoodsReceivedNumber, Description = "Goods Received Number")]
		public string? GoodsReceivedNumber { get; set; }

		/// <summary>
		/// K1112 - Cube
		/// </summary>
		[QDasField(Name = PartFields.Cube, Description = "Cube")]
		public string? Cube { get; set; }

		/// <summary>
		/// K1113 - Location
		/// </summary>
		[QDasField(Name = PartFields.Location, Description = "Location")]
		public string? Location { get; set; }

		/// <summary>
		/// K1114 - Device
		/// </summary>
		[QDasField(Name = PartFields.Device, Description = "Device")]
		public string? Device { get; set; }

		// QDAS doc says string but it should be date
		/// <summary>
		/// K1115 - Production Date
		/// </summary>
		[QDasField(Name = PartFields.ProductionDate, Description = "Production Date")]
		public string? ProductionDate { get; set; }

		/// <summary>
		/// K1201 - Test Facility Number Text
		/// </summary>
		[QDasField(Name = PartFields.TestFacilityNumberText, Description = "Test Facility Number Text")]
		public string? TestFacilityNumberText { get; set; }

		/// <summary>
		/// K1202 - Test Facility Description
		/// </summary>
		[QDasField(Name = PartFields.TestFacilityDescription, Description = "Test Facility Description")]
		public string? TestFacilityDescription { get; set; }

		/// <summary>
		/// K1203 - Reason For Test
		/// </summary>
		[QDasField(Name = PartFields.ReasonForTest, Description = "Reason For Test")]
		public string? ReasonForTest { get; set; }

		/// <summary>
		/// K1204 - Test Begin
		/// </summary>
		[QDasField(Name = PartFields.TestBegin, Description = "Test Begin")]
		public DateTime TestBegin { get; set; }

		/// <summary>
		/// K1205 - Test End
		/// </summary>
		[QDasField(Name = PartFields.TestEnd, Description = "Test End")]
		public DateTime TestEnd { get; set; }

		/// <summary>
		/// K1206 - Test Location
		/// </summary>
		[QDasField(Name = PartFields.TestLocation, Description = "Test Location")]
		public string? TestLocation { get; set; }

		/// <summary>
		/// K1207 - Test Plan Developer
		/// </summary>
		[QDasField(Name = PartFields.TestPlanDeveloper, Description = "Test Plan Developer")]
		public string? TestPlanDeveloper { get; set; }

		/// <summary>
		/// K1208 - Test Facility Number
		/// </summary>
		[QDasField(Name = PartFields.TestFacilityNumber, Description = "Test Facility Number")]
		public int TestFacilityNumber { get; set; }

		/// <summary>
		/// K1209 - Inspection type (inspection identifier)
		/// </summary>
		[QDasField(Name = PartFields.InspectionType, Description = "Inspection type (inspection identifier)")]
		public string? InspectionType { get; set; }

		/// <summary>
		/// K1210 - Measurement Type
		/// </summary>
		[QDasField(Name = PartFields.MeasurementType, Description = "Measurement Type")]
		public int MeasurementType { get; set; }

		/// <summary>
		/// K1211 - Standard Master Number (Text)
		/// </summary>
		[QDasField(Name = PartFields.StandardMasterNumberText, Description = "Standard Master Number (Text)")]
		public string? StandardMasterNumberText { get; set; }

		/// <summary>
		/// K1212 - Standard Master Description
		/// </summary>
		[QDasField(Name = PartFields.StandardMasterDescription, Description = "Standard Master Description")]
		public string? StandardMasterDescription { get; set; }

		/// <summary>
		/// K1215 - Standard Master Number
		/// </summary>
		[QDasField(Name = PartFields.StandardMasterNumber, Description = "Standard Master Number")]
		public int StandardMasterNumber { get; set; }

		/// <summary>
		/// K1221 - Inspector Number (Text)
		/// </summary>
		[QDasField(Name = PartFields.InspectorNumberText, Description = "Inspector Number (Text)")]
		public string? InspectorNumberText { get; set; }

		/// <summary>
		/// K1222 - Inspector Name
		/// </summary>
		[QDasField(Name = PartFields.InspectorName, Description = "Inspector Name")]
		public string? InspectorName { get; set; }

		/// <summary>
		/// K1223 - Inspector Number
		/// </summary>
		[QDasField(Name = PartFields.InspectorNumber, Description = "Inspector Number")]
		public int InspectorNumber { get; set; }

		/// <summary>
		/// K1230 - Gage room
		/// </summary>
		[QDasField(Name = PartFields.GageRoom, Description = "Gage room")]
		public string? GageRoom { get; set; }

		/// <summary>
		/// K1231 - Measurement Program Number
		/// </summary>
		[QDasField(Name = PartFields.MeasurementProgramNumber, Description = "Measurement Program Number")]
		public string? MeasurementProgramNumber { get; set; }

		/// <summary>
		/// K1232 - Measurement Program Version
		/// </summary>
		[QDasField(Name = PartFields.MeasurementProgramVersion, Description = "Measurement Program Version")]
		public string? MeasurementProgramVersion { get; set; }

		/// <summary>
		/// K1301 - Client
		/// </summary>
		[QDasField(Name = PartFields.Client, Description = "Client")]
		public int Client { get; set; }

		/// <summary>
		/// K1302 - Test Batch
		/// </summary>
		[QDasField(Name = PartFields.TestBatch, Description = "Test Batch")]
		public string? TestBatch { get; set; }

		/// <summary>
		/// K1303 - Plant
		/// </summary>
		[QDasField(Name = PartFields.Plant, Description = "Plant")]
		public string? Plant { get; set; }

		/// <summary>
		/// K1304 - Plant Number
		/// </summary>
		[QDasField(Name = PartFields.PlantNumber, Description = "Plant Number")]
		public string? PlantNumber { get; set; }

		/// <summary>
		/// K1311 - Production order
		/// </summary>
		[QDasField(Name = PartFields.ProductionOrder, Description = "Production order")]
		public string? ProductionOrder { get; set; }

		/// <summary>
		/// K1341 - Test Plan Number Text
		/// </summary>
		[QDasField(Name = PartFields.TestPlanNumberText, Description = "Test Plan Number Text")]
		public string? TestPlanNumberText { get; set; }

		/// <summary>
		/// K1342 - Test Plan Name
		/// </summary>
		[QDasField(Name = PartFields.TestPlanName, Description = "Test Plan Name")]
		public string? TestPlanName { get; set; }

		// should be datetime type
		/// <summary>
		/// K1343 - Test Plan Creation Date
		/// </summary>
		[QDasField(Name = PartFields.TestPlanCreationDate, Description = "Test Plan Creation Date")]
		public string? TestPlanCreationDate { get; set; }

		/// <summary>
		/// K1344 - Test Plan Creator
		/// </summary>
		[QDasField(Name = PartFields.TestPlanCreator, Description = "Test Plan Creator")]
		public string? TestPlanCreator { get; set; }

		/// <summary>
		/// K1350 - Output Report File
		/// </summary>
		[QDasField(Name = PartFields.OutputReportFile, Description = "Output Report File")]
		public string? OutputReportFile { get; set; }

		/// <summary>
		/// K1800 - User Field Description 1
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription1, Description = "User Field Description 1")]
		public string? UserFieldDescription1 { get; set; }

		/// <summary>
		/// K1801 - User Field Type 1
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType1, Description = "User Field Type 1")]
		public string? UserFieldType1 { get; set; }

		/// <summary>
		/// K1802 - User Field Content 1
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent1, Description = "User Field Content 1")]
		public string? UserFieldContent1 { get; set; }

		/// <summary>
		/// K1810 - User Field Description 2
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription2, Description = "User Field Description 2")]
		public string? UserFieldDescription2 { get; set; }

		/// <summary>
		/// K1811 - User Field Type 2
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType2, Description = "User Field Type 2")]
		public string? UserFieldType2 { get; set; }

		/// <summary>
		/// K1812 - User Field Content 2
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent2, Description = "User Field Content 2")]
		public string? UserFieldContent2 { get; set; }

		/// <summary>
		/// K1820 - User Field Description 3
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription3, Description = "User Field Description 3")]
		public string? UserFieldDescription3 { get; set; }

		/// <summary>
		/// K1821 - User Field Type 3
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType3, Description = "User Field Type 3")]
		public string? UserFieldType3 { get; set; }

		/// <summary>
		/// K1822 - User Field Content 3
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent3, Description = "User Field Content 3")]
		public string? UserFieldContent3 { get; set; }

		/// <summary>
		/// K1830 - User Field Description 4
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription4, Description = "User Field Description 4")]
		public string? UserFieldDescription4 { get; set; }

		/// <summary>
		/// K1831 - User Field Type 4
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType4, Description = "User Field Type 4")]
		public string? UserFieldType4 { get; set; }

		/// <summary>
		/// K1832 - User Field Content 4
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent4, Description = "User Field Content 4")]
		public string? UserFieldContent4 { get; set; }

		/// <summary>
		/// K1840 - User Field Description 5
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription5, Description = "User Field Description 5")]
		public string? UserFieldDescription5 { get; set; }

		/// <summary>
		/// K1841 - User Field Type 5
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType5, Description = "User Field Type 5")]
		public string? UserFieldType5 { get; set; }

		/// <summary>
		/// K1842 - User Field Content 5
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent5, Description = "User Field Content 5")]
		public string? UserFieldContent5 { get; set; }

		/// <summary>
		/// K1850 - User Field Description 6
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription6, Description = "User Field Description 6")]
		public string? UserFieldDescription6 { get; set; }

		/// <summary>
		/// K1851 - User Field Type 6
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType6, Description = "User Field Type 6")]
		public string? UserFieldType6 { get; set; }

		/// <summary>
		/// K1852 - User Field Content 6
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent6, Description = "User Field Content 6")]
		public string? UserFieldContent6 { get; set; }

		/// <summary>
		/// K1860 - User Field Description 7
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription7, Description = "User Field Description 7")]
		public string? UserFieldDescription7 { get; set; }

		/// <summary>
		/// K1861 - User Field Type 7
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType7, Description = "User Field Type 7")]
		public string? UserFieldType7 { get; set; }

		/// <summary>
		/// K1862 - User Field Content 7
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent7, Description = "User Field Content 7")]
		public string? UserFieldContent7 { get; set; }

		/// <summary>
		/// K1870 - User Field Description 8
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription8, Description = "User Field Description 8")]
		public string? UserFieldDescription8 { get; set; }

		/// <summary>
		/// K1871 - User Field Type 8
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType8, Description = "User Field Type 8")]
		public string? UserFieldType8 { get; set; }

		/// <summary>
		/// K1872 - User Field Content 8
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent8, Description = "User Field Content 8")]
		public string? UserFieldContent8 { get; set; }

		/// <summary>
		/// K1880 - User Field Description 9
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription9, Description = "User Field Description 9")]
		public string? UserFieldDescription9 { get; set; }

		/// <summary>
		/// K1881 - User Field Type 9
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType9, Description = "User Field Type 9")]
		public string? UserFieldType9 { get; set; }

		/// <summary>
		/// K1882 - User Field Content 9
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent9, Description = "User Field Content 9")]
		public string? UserFieldContent9 { get; set; }

		/// <summary>
		/// K1890 - User Field Description 10
		/// </summary>
		[QDasField(Name = PartFields.UserFieldDescription10, Description = "User Field Description 10")]
		public string? UserFieldDescription10 { get; set; }

		/// <summary>
		/// K1891 - User Field Type 10
		/// </summary>
		[QDasField(Name = PartFields.UserFieldType10, Description = "User Field Type 10")]
		public string? UserFieldType10 { get; set; }

		/// <summary>
		/// K1892 - User Field Content 10
		/// </summary>
		[QDasField(Name = PartFields.UserFieldContent10, Description = "User Field Content 10")]
		public string? UserFieldContent10 { get; set; }

		/// <summary>
		/// K1900 - Remark
		/// </summary>
		[QDasField(Name = PartFields.Remark, Description = "Remark")]
		public string? Remark { get; set; }

		/// <summary>
		/// K1997 - Part GUID
		/// </summary>
		[QDasField(Name = PartFields.PartGuid, Description = "Part GUID")]
		public Guid PartGuid { get; set; }

		/// <summary>
		/// K8500 - Subgroup size
		/// </summary>
		[QDasField(Name = PartFields.SubgroupSize, Description = "Subgroup size")]
		public double SubgroupSize { get; set; }

		/// <summary>
		/// K8501 - Subgroup type
		/// </summary>
		[QDasField(Name = PartFields.SubgroupType, Description = "Subgroup type")]
		public double SubgroupType { get; set; }
	}
}