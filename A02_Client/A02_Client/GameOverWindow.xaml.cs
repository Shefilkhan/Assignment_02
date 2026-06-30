/*
* FILE : GameOverWindow.xaml.cs
* PROJECT : PROG2126 - A02 - TCP/IP
* PROGRAMMER : Chase McCash, Shefilkhan Firozkhan, Shreyans Kalpesh
* FIRST VERSION : 2026-02-08
* DESCRIPTION :
* This file contains the logic for the game over window of the word puzzle game
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace A02_Client
{
    /// <summary>
    /// Interaction logic for GameOverWindow.xaml
    /// </summary>
    public partial class GameOverWindow : Window
    {
        public bool PlayAgain { get; private set; }

        public GameOverWindow()
        {
            InitializeComponent();
            btnYes.Click += (_, __) =>
            {
                PlayAgain = true;
                Close();
            };

            btnNo.Click += (_, __) =>
            {
                PlayAgain = false;
                Close();
            };
        }

        private void btnYes_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
