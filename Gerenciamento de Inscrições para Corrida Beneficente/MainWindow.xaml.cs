using System.Windows;

namespace GerenciamentoInscricoes.CorridaBeneficente;
{
    public partial class MainWindow : Window
    {
        private GerenciadorInscricoes gerenciador;

        public MainWindow()
        {
            InitializeComponent();
            gerenciador = new GerenciadorInscricoes("Corrida Beneficente", System.DateTime.Now, 50.00m);
            AtualizarTela();
        }

        private void btnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNome.Text) &&
                !string.IsNullOrWhiteSpace(txtCPF.Text))
            {
                gerenciador.CadastrarParticipante(txtNome.Text, txtCPF.Text, txtEmail.Text, txtTelefone.Text);
                AtualizarTela();
            }
        }

        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            if (dgParticipantes.SelectedItem is Participante participante)
            {
                gerenciador.RemoverParticipante(participante.NumeroInscricao);
                AtualizarTela();
            }
        }

        private void AtualizarTela()
        {
            dgParticipantes.ItemsSource = null;
            dgParticipantes.ItemsSource = gerenciador.ListarParticipantes();

            txtTotalParticipantes.Text = gerenciador.ObterTotalParticipantes().ToString();
            txtTotalArrecadado.Text = $"R$ {gerenciador.ObterTotalArrecadado():F2}";
        }
    }
}
