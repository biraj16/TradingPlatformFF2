// TradingConsole.Wpf/ViewModels/TradeSignalViewModel.cs
using System.Collections.ObjectModel;
using TradingConsole.Core.Models;
using TradingConsole.Wpf.Services;

namespace TradingConsole.Wpf.ViewModels
{
    public class TradeSignalViewModel : ObservableModel
    {
        private AnalysisResult? _niftyAnalysisResult;
        public AnalysisResult? NiftyAnalysisResult { get => _niftyAnalysisResult; set => SetProperty(ref _niftyAnalysisResult, value); }

        // --- FIX: Renamed properties to match the XAML binding ---
        public ObservableCollection<string> BullishFactors { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> BearishFactors { get; } = new ObservableCollection<string>();

        public TradeSignalViewModel()
        {
        }

        public void UpdateSignalResult(AnalysisResult newResult)
        {
            if (newResult.Symbol != "Nifty 50")
            {
                return;
            }

            NiftyAnalysisResult = newResult;

            // --- This logic now correctly populates the renamed collections ---
            BullishFactors.Clear();
            BearishFactors.Clear();

            if (newResult.AllBullishFactors != null)
            {
                foreach (var driver in newResult.AllBullishFactors)
                {
                    BullishFactors.Add(driver);
                }
            }

            if (newResult.AllBearishFactors != null)
            {
                foreach (var driver in newResult.AllBearishFactors)
                {
                    BearishFactors.Add(driver);
                }
            }
        }
    }
}