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

namespace SystemFinance
{
    public partial class DepositarWindow : Window
    {
        private double saldo;

        public DepositarWindow(double saldo)
        {
            InitializeComponent();
            this.saldo = saldo;
        }

        private void Confirmar_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtValor.Text, out double valor) && valor > 0)
            {
                saldo += valor;
                MessageBox.Show($"Depósito de R$ {valor:F2} realizado!");
                Close();
            }
            else
            {
                MessageBox.Show("Valor inválido!");
            }
        }
    }
}

