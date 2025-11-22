using CMCSv2.Data;
using CMCSv2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CMCSv2.Services
{
    public interface IClaimService
    {
        Task<IEnumerable<Claim>> GetClaimsForUserAsync(string lecturerName);
        Task<IEnumerable<Claim>> GetAllClaimsAsync();
        Task<IEnumerable<Claim>> GetClaimsByLecturerAsync(int lecturerId);
        Task<Claim?> GetClaimByIdAsync(int id);
        Task AddClaimAsync(Claim claim);
        Task VerifyClaimAsync(int claimId, int verifierId);
        Task ApproveClaimAsync(int claimId, int approverId);
        Task RejectClaimAsync(int claimId, string reason);
        Task AddClaimWithDocumentAsync(Claim claim, string filePath);
    }

    public class EfClaimService : IClaimService
    {
        private readonly CMCSContext _context;
        private readonly IFileStorageService _fileStorage;

        public EfClaimService(CMCSContext context, IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<IEnumerable<Claim>> GetClaimsForUserAsync(string lecturerName)
        {
            return await _context.Claims
                .Where(c => c.LecturerName == lecturerName)
                .ToListAsync();
        }


        public async Task<IEnumerable<Claim>> GetAllClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Documents)
                .OrderByDescending(c => c.DateSubmitted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Claim>> GetClaimsByLecturerAsync(int lecturerId)
        {
            return await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.LecturerId == lecturerId)
                .OrderByDescending(c => c.DateSubmitted)
                .ToListAsync();
        }

        public async Task<Claim?> GetClaimByIdAsync(int id)
        {
            return await _context.Claims
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.ClaimId == id);
        }

        public async Task AddClaimAsync(Claim claim)
        {
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
        }

        public async Task VerifyClaimAsync(int claimId, int verifierId)
        {
            Debug.WriteLine($"VerifyClaimAsync called with: ClaimId={claimId}, VerifierId={verifierId}");

            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                Debug.WriteLine("Claim was NOT found in database.");
                return;
            }

            Debug.WriteLine($"Claim found. Current Status: {claim.Status}");


            claim.Status = ClaimStatus.Verified;
            claim.VerifiedByUserId = verifierId;
            claim.VerifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

           Debug.WriteLine("Claim successfully verified and saved.");
        }

        public async Task ApproveClaimAsync(int claimId, int approverId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return;

            claim.Status = ClaimStatus.Approved;
            claim.ApprovedByUserId = approverId;
            claim.ApprovedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task RejectClaimAsync(int claimId, string reason)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return;

            claim.Status = ClaimStatus.Rejected;
            claim.Notes = reason;
            await _context.SaveChangesAsync();
        }

        public async Task AddClaimWithDocumentAsync(Claim claim, string filePath)
        {
            try
            {
                //Save claim first so it gets ClaimId
                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                //Save the file and link it to the claim
                using var stream = File.OpenRead(filePath);
                var fileInfo = new FileInfo(filePath);

                await _fileStorage.SaveFileAsync(
                    claim.Id,
                    fileInfo.Name,
                    stream,
                    "application/octet-stream",
                    fileInfo.Length
                );
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? "(no inner exception)";
                MessageBox.Show(
                    $"DB save failed: {ex.Message}\nInner: {inner}",
                    "DB Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                throw; // rethrow so the ViewModel knows something went wrong
            }
        }
    }
}



