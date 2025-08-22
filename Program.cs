using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Drawing; 

class Program
{
    [STAThread]
    static void Main()
    {

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        //Creamos ventana 
        Form ventana = new Form(); 
        ventana.Text = "Pieda, Papel o Tijera";
        ventana.Width = 500;
        ventana.Height = 400;
        ventana.StartPosition = FormStartPosition.CenterScreen;

        //Mostrar opciones 
        Label etiqueta = new Label();
        etiqueta.Text = "Elige entre\nPiedra / Papel / Tijera";
        etiqueta.Font = new Font("Arial", 18, FontStyle.Bold); 
        etiqueta.ForeColor = Color.DarkBlue;
        etiqueta.AutoSize = true;
        etiqueta.Location = new Point(150, 30);

        //botones
        Button btnPiedra = new Button();
        btnPiedra.Text = "Piedra";
        btnPiedra.Font = new Font("Arial", 14);
        btnPiedra.Size = new Size(120, 50);
        btnPiedra.Location = new Point(50, 100);

        Button btnPapel = new Button();
        btnPapel.Text = "Papel";
        btnPapel.Font = new Font("Arial", 14);
        btnPapel.Size = new Size(120, 50);
        btnPapel.Location = new Point(190, 100);

        Button btnTijera = new Button();
        btnTijera.Text = "Tijera";
        btnTijera.Font = new Font("Arial", 14);
        btnTijera.Size = new Size(120, 50);
        btnTijera.Location = new Point(330, 100);

        // Resultado final
        Label resultado = new Label();
        resultado.Text = "";
        resultado.Font = new Font("Arial", 20, FontStyle.Bold);
        resultado.ForeColor = Color.DarkRed;
        resultado.AutoSize = true;
        resultado.Location = new Point(150, 200);

        //Juego
        string[] opcionesComputadora = { "Piedra", "Papel", "Tijera" };
        Random rnd = new Random();

        void Jugar(string eleccionJugador)
        {
            string eleccionComputadora = opcionesComputadora[rnd.Next(opcionesComputadora.Length)];
            string mensaje;

            if (eleccionJugador == eleccionComputadora)
            {
                mensaje = $"Empate \nTú: {eleccionJugador} | CPU: {eleccionComputadora}";
            }
            else if (
                (eleccionJugador == "Piedra" && eleccionComputadora == "Tijera") ||
                (eleccionJugador == "Papel" && eleccionComputadora == "Piedra") ||
                (eleccionJugador == "Tijera" && eleccionComputadora == "Papel")
            )
            {
                mensaje = $"¡Ganaste! \nTú: {eleccionJugador}\n CPU: {eleccionComputadora}";
            }
            else
            {
                mensaje = $"Perdiste \nTú: {eleccionJugador}\n CPU: {eleccionComputadora}";
            }

            resultado.Text = mensaje;
        }

        // Eventos de los botones
        btnPiedra.Click += (s, e) => Jugar("Piedra");
        btnPapel.Click += (s, e) => Jugar("Papel");
        btnTijera.Click += (s, e) => Jugar("Tijera");

        // Agregar controles a la ventana
        ventana.Controls.Add(etiqueta);
        ventana.Controls.Add(btnPiedra);
        ventana.Controls.Add(btnPapel);
        ventana.Controls.Add(btnTijera);
        ventana.Controls.Add(resultado);

        // Mostrar ventana
        Application.Run(ventana);
        
    }
}
