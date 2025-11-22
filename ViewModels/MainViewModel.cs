using CMCSv2.Models;
using CMCSv2.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;


namespace CMCSv2.ViewModels
{
    public class MainViewModel : BaseViewModel
    {

        private readonly IClaimService _claimService;
        private readonly DispatcherTimer _refreshTimer;

        // Form fields
        private string _lecturerName = string.Empty;
        private string _description = string.Empty;
        private decimal _amount;
        private string _supportingDocumentName = string.Empty;
        private string _supportingDocumentPath = string.Empty;
        private DateTime _selectedDate = DateTime.Today;

        private Claim? _selectedClaim;

        //Observable collections
        public ObservableCollection<Claim> MyClaims { get; } = new();
        public ObservableCollection<Claim> AllClaims { get; } = new();

        // Form Properties
        public string LecturerName
        {
            get => _lecturerName;
            set => SetProperty(ref _lecturerName, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public decimal Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        public string SupportingDocumentName
        {
            get => _supportingDocumentName;
            set => SetProperty(ref _supportingDocumentName, value);
        }

        public string SupportingDocumentPath
        {
            get => _supportingDocumentPath;
            set => SetProperty(ref _supportingDocumentPath, value);
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }

        public Claim? SelectedClaim
        {
            get => _selectedClaim;
            set => SetProperty(ref _selectedClaim, value);
        }

        // Commands
        public ICommand SubmitClaimCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand UploadCommand { get; }

        public ICommand ApproveCommand { get; }
        public ICommand VerifyCommand { get; }
        public ICommand RefreshCommand { get; }

        public MainViewModel(IClaimService claimService)
        {
            _claimService = claimService;

            SubmitClaimCommand = new RelayCommand(async _ => await SubmitClaimAsync(), _ => CanSubmitClaim());
            ClearCommand = new RelayCommand(_ => ClearForm());
            UploadCommand = new RelayCommand(_ => UploadDocument());

            ApproveCommand = new RelayCommand(async _ => await ApproveClaim(), _ => CanModifyClaim());
            VerifyCommand = new RelayCommand(async _ => await VerifyClaim(), _ => CanModifyClaim());
            RefreshCommand = new RelayCommand(async _ => await LoadClaimsAsync());

            _ = LoadClaimsAsync();

            //Auto-refresh setup
            _refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(10) // refresh every 10 seconds
            };
            _refreshTimer.Tick += async (s, e) => await LoadClaimsAsync();
            _refreshTimer.Start();
        }

        private bool CanSubmitClaim()
        {
            return !string.IsNullOrWhiteSpace(LecturerName)
                && !string.IsNullOrWhiteSpace(Description)
                && Amount > 0;
        }

        private void ClearForm()
        {
            LecturerName = string.Empty;
            Description = string.Empty;
            Amount = 0;
            SupportingDocumentName = string.Empty;
            SelectedDate = DateTime.Today;
        }

        private void UploadDocument()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Supporting Document",
                Filter = "PDF files (*.pdf)|*.pdf|Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*"
            };

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                // Save the filename (or full path if you prefer)
                SupportingDocumentPath = openFileDialog.FileName;
                SupportingDocumentName = Path.GetFileName(openFileDialog.FileName);

            }
        }     

        private bool CanModifyClaim() => SelectedClaim != null;

        private async Task ApproveClaim()
        {
            if (SelectedClaim == null) return;
            
            await _claimService.ApproveClaimAsync(SelectedClaim.Id, SessionManager.UserId);
            await LoadClaimsAsync();
        }

        private async Task VerifyClaim()
        {
            if (SelectedClaim == null) return;

            await _claimService.VerifyClaimAsync(SelectedClaim.Id, SessionManager.UserId);
            await LoadClaimsAsync();
        }

        private async Task LoadClaimsAsync()
        {
            var all = await _claimService.GetAllClaimsAsync();
            AllClaims.Clear();
            foreach (var c in all)
                AllClaims.Add(c);

            var mine = await _claimService.GetClaimsForUserAsync(SessionManager.Username);
            MyClaims.Clear();
            foreach (var c in mine)
                MyClaims.Add(c);
        }

        private async Task SubmitClaimAsync()
        {
            try
            {
                var claim = new Claim
                {
                    LecturerId = SessionManager.UserId,
                    LecturerName = SessionManager.Username,
                    Description = Description,
                    Amount = Amount,
                    DateSubmitted = SelectedDate,
                    Status = ClaimStatus.Pending,
                    SupportingDocumentName = SupportingDocumentName

                };

                if (!string.IsNullOrEmpty(SupportingDocumentPath))
                {
                    await _claimService.AddClaimWithDocumentAsync(claim, SupportingDocumentPath);
                }
                else
                {
                    await _claimService.AddClaimAsync(claim);
                }

                ClearForm();
                await LoadClaimsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting claim:\n{ex.Message}");
            }
        }
    }

}
