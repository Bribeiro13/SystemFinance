using System.Windows;

namespace SystemFinance
{
    public partial class MainWindow : Window
    {
        private double saldo = 0.0;

        public MainWindow()
        {
            InitializeComponent();
            AtualizarSaldo();
        }

        private void AtualizarSaldo()
        {
            txtSaldo.Text = $"R$ {saldo:F2}";
        }

        private void Sacar_Click(object sender, RoutedEventArgs e)
        {
            var sacarWindow = new SacarWindow(saldo);
            sacarWindow.ShowDialog();
            AtualizarSaldo();
        }

        private void Depositar_Click(object sender, RoutedEventArgs e)
        {
            var depositarWindow = new DepositarWindow(saldo);
            depositarWindow.ShowDialog();
            AtualizarSaldo();
        }

        private void Transferir_Click(object sender, RoutedEventArgs e)
        {
            var transferirWindow = new TransferirWindow(saldo);
            transferirWindow.ShowDialog();
            AtualizarSaldo();
        }

        private void Poupanca_Click(object sender, RoutedEventArgs e)
        {
            var poupancaWindow = new PoupancaWindow(saldo);
            poupancaWindow.ShowDialog();
            AtualizarSaldo();
        }
    }
}
