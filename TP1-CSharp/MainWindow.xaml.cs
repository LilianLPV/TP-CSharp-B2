using System.Text;
using System.Windows;
using System.Windows;
using System.IO;   
using System;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TP1_CSharp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MonBouton_Click(object sender, RoutedEventArgs e)
        {
            string cheminBureau = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    
            string cheminFichier = System.IO.Path.Combine(cheminBureau, "MonPremierFichier.txt");    

            string contenu = "AAAAAAAAAAH TESTTETETETTETT";
    

            File.WriteAllText(cheminFichier, contenu);
    
            MessageBox.Show("AHHHHHHHHHHHHHHH TEST");
        }
    }
