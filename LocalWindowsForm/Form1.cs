using Microsoft.VisualBasic;

namespace LocalWindowsForm
{
    public partial class Form1 : Form
    {
        int[] numeros = new int[10];
        string input;
        int i = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            for (i = 0; i < 10; i++)
            {
                string input = Interaction.InputBox("Por favor, ingrese 10 numeros");
                numeros[i] = int.Parse(input);
            }
            MessageBox.Show("Numeros ingresados correctamente");
        }
    }
}
