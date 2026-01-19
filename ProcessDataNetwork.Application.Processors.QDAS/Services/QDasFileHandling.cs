using Microsoft.Extensions.Options;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Models;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ProcessDataNetwork.Application.Processors.QDAS.Transfer.QDasPreprocessor.Options;

namespace ProcessDataNetwork.Application.Processors.QDAS.Services
{
    public class QDasFileHandling(IOptions<QDasPreprocessorInterfaceOptions> options): IQDasFileHandling
    {
        private static string SanitizePathSegment(string segment)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var invalidChar in invalidChars)
            {
                segment = segment.Replace(invalidChar.ToString(), string.Empty);
            }

            segment = segment.Trim().TrimEnd('.');

            return segment;
        }

        public async Task<QDasTransferResult> SendDfqToCmmExportPath(string base64String, string equipment, string process)
        {
            var transferResult = new QDasTransferResult { Success = false };
            var rootPath = options.Value.CmmExportPath;

            if (string.IsNullOrWhiteSpace(base64String))
            {
                transferResult.Errors.Add("DFQ Base64 content is empty.");
                return transferResult;
            }

            if (string.IsNullOrWhiteSpace(rootPath))
            {
                transferResult.Errors.Add("External file share root path is not configured.");
                return transferResult;
            }

            if (string.IsNullOrWhiteSpace(equipment) || string.IsNullOrWhiteSpace(process))
            {
                transferResult.Errors.Add("Equipment or process is empty");
                return transferResult;
            }

            var safeEquipment = SanitizePathSegment(equipment);
            var safeProcess = SanitizePathSegment(process);
            var targetDirectoryPath = Path.Combine(rootPath, safeEquipment, safeProcess);

            try
            {
                Directory.CreateDirectory(targetDirectoryPath);
            }
            catch (Exception exception)
            {
                transferResult.Errors.Add($"Failed to ensure directory '{targetDirectoryPath}': {exception.Message}");
                return transferResult;
            }

            var fileName = $"Export-{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss-fff}.dfq";
            var filePath = Path.Combine(targetDirectoryPath, fileName);

            byte[] dfqBytes;
            try
            {
                dfqBytes = Convert.FromBase64String(base64String);
                if (dfqBytes.Length == 0)
                {
                    transferResult.Errors.Add("Decoded DFQ content is empty.");
                    return transferResult;
                }
            }
            catch (FormatException)
            {
                transferResult.Errors.Add("Received DFQ data is not valid Base64.");
                return transferResult;
            }

            try
            {
                await File.WriteAllBytesAsync(filePath, dfqBytes);
                transferResult.Success = true;
                return transferResult;
            }
            catch (Exception exception)
            {
                transferResult.Errors.Add($"Error writing DFQ file to '{filePath}': {exception.Message}");
                return transferResult;
            }
        }

        public async Task WriteOutputDataToFile(QDasRequestDto qDasRequestDto)
        {
            string directoryPath = @"\\denue01fi03\General\Transfer\HeidTh";
            string fileName = $"QDasRequestData-{DateTime.UtcNow:yyyy-MM-dd_HH-mm-ss-fff}.json";
            string filePath = Path.Combine(directoryPath, fileName);

            try
            {
                Directory.CreateDirectory(directoryPath);
                string jsonString = JsonSerializer.Serialize(qDasRequestDto, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(filePath, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing JSON file: " + ex.Message);
            }
        }
    }
}
