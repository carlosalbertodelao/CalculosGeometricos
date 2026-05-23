namespace CalculosGeometricos;

public partial class Form1 : Form
{
    ComboBox cmbFiguras;
    ComboBox cmbCalculos;
    TextBox txtResultado;
    Button btnCalcular;
    Label lblCampo1;
    Label lblCampo2;
    Label lblCampo3;
    TextBox txtCampo1;
    TextBox txtCampo2;
    TextBox txtCampo3;
    public Form1()
    {
        InitializeComponent();
        InicializarComponentes();
    }
    public void InicializarComponentes()
    {
        this.Size = new Size(300, 310);
        // Etiqueta figura 
        Label lblFigura = new Label();
        lblFigura.Text = "Figura:)";
        lblFigura.Location = new Point(13, 13);
        lblFigura.Size = new Size(40, 15);
        this.Controls.Add(lblFigura);

        //ComboBox figura 
        cmbFiguras = new ComboBox();
        cmbFiguras.Items.Add("Cuadrado");
        cmbFiguras.Items.Add("Rectangulo");
        cmbFiguras.Items.Add("Trinagulo");
        cmbFiguras.Items.Add("Rombo");
        cmbFiguras.Size = new Size(120, 23);
        cmbFiguras.Location = new Point(13, 30);
        this.Controls.Add(cmbFiguras);

        // Etiqueta calculo
        Label lblCalculo = new Label();
        lblCalculo.Text = "Calculo";
        lblCalculo.Size = new Size(50, 15);
        lblCalculo.Location = new Point(151, 15);
        this.Controls.Add(lblCalculo);

        //ComboBox  calculos
        cmbCalculos = new ComboBox();
        cmbCalculos.Items.Add("Area");
        cmbCalculos.Items.Add("Perimetro");
        cmbCalculos.Size = new Size(120, 23);
        cmbCalculos.Location = new Point(151, 30);
        this.Controls.Add(cmbCalculos);

        // boton calcular 
        btnCalcular = new Button();
        btnCalcular.Text = "Calcular";
        btnCalcular.AutoSize = true;
        btnCalcular.Location = new Point(165, 180);
        this.Controls.Add(btnCalcular);

        //LAbel resultado
        Label lblResultado = new Label();
        lblResultado.Text = "Resultado:";
        lblResultado.AutoSize = true;
        lblResultado.Location = new Point(15, 240);
        this.Controls.Add(lblResultado);

        //Textbox Resultado
        txtResultado = new TextBox();
        txtResultado.Size = new Size(100, 30);
        txtResultado.Location = new Point(80, 240);
        this.Controls.Add(txtResultado);

        // Asignar eventos a comboBox
        cmbFiguras.SelectedIndexChanged += new EventHandler(cmb_SelectedIndexchaged);
        cmbCalculos.SelectedIndexChanged += new EventHandler(cmb_SelectedIndexchaged);

        // valores de campos genericos 
        lblCampo1 = new Label();
        lblCampo2 = new Label();
        lblCampo3 = new Label();
        lblCampo1.Text = "1";
        lblCampo2.Text = "2";
        lblCampo3.Text = "3";
        lblCampo1.AutoSize = true;
        lblCampo2.AutoSize = true;
        lblCampo3.AutoSize = true;
        lblCampo1.Location = new Point(15, 60);
        lblCampo2.Location = new Point(15, 90);
        lblCampo3.Location = new Point(15, 120);
        this.Controls.Add(lblCampo1);
        this.Controls.Add(lblCampo2);
        this.Controls.Add(lblCampo3);

        txtCampo1 = new TextBox();
        txtCampo2 = new TextBox();
        txtCampo3 = new TextBox();
        txtCampo1.Size = new Size(80, 20);
        txtCampo2.Size = new Size(80, 20);
        txtCampo3.Size = new Size(80, 20);
        txtCampo1.Location = new Point(80, 60);
        txtCampo2.Location = new Point(80, 90);
        txtCampo3.Location = new Point(80, 120);
        lblCampo1.Visible = false;
        lblCampo2.Visible = false;
        lblCampo3.Visible = false;
        txtCampo1.Visible = false;
        txtCampo2.Visible = false;
        txtCampo3.Visible = false;
        this.Controls.Add(txtCampo1);
        this.Controls.Add(txtCampo2);
        this.Controls.Add(txtCampo3);

        //Evento click al boton 
        btnCalcular.Click += new EventHandler(btnCalcular_Click);
    }
    private void cmb_SelectedIndexchaged(object sender, EventArgs e)
    {
        if (this.cmbCalculos.SelectedIndex != -1 && this.cmbFiguras.SelectedIndex != -1)
        {
            switch (this.cmbFiguras.SelectedItem)
            {
                case "Cuadrado":
                    if (this.cmbCalculos.SelectedItem == "Perimetro")
                    {
                        double lado = double.Parse(txtCampo1.Text);
                        double resultado = 4 * lado;
                        txtResultado.Text = resultado.ToString();
                    }
                    else
                    {
                        double lado = double.Parse(txtCampo1.Text);
                        double resultado = lado * lado;
                        txtResultado.Text = resultado.ToString();
                    }

                    break;
                case "Triangulo":
                    if (this.cmbCalculos.SelectedItem == "Perimetro")
                    {

                    }
                    else
                    {

                    }
                    break;
            }
        }
    }
    private void btnCalcular_Click(object sender, EventArgs e)
    {
        if (this.cmbCalculos.SelectedIndex != -1 && this.cmbFiguras.SelectedIndex != -1)
        {

        }


    }
}

