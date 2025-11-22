using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using CMCSv2.Models;
using CMCSv2.Services;
using CMCSv2.ViewModels;


namespace CMCSv2.Views
{
    
    public partial class MainWindow : Window
    {

        public MainWindow(IClaimService claimService)
        {
            InitializeComponent();

            // Bind MainViewModel as the DataContext for WPF bindings
            DataContext = new MainViewModel(claimService);
        }
        
    }
}

       
        
