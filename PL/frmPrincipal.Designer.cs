namespace BotGraficoTrader
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnIniciar = new Button();
            timerCaptura = new System.Windows.Forms.Timer(components);
            btnParar = new Button();
            btnCapturaManual = new Button();
            btnFechamento = new Button();
            timerFechamentoVela = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(12, 12);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(173, 57);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar Captura";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // timerCaptura
            // 
            timerCaptura.Interval = 120000;
            timerCaptura.Tick += timerCaptura_Tick;
            // 
            // btnParar
            // 
            btnParar.Location = new Point(191, 12);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(173, 57);
            btnParar.TabIndex = 1;
            btnParar.Text = "Parar Captura";
            btnParar.UseVisualStyleBackColor = true;
            btnParar.Click += btnParar_Click;
            // 
            // btnCapturaManual
            // 
            btnCapturaManual.Location = new Point(191, 75);
            btnCapturaManual.Name = "btnCapturaManual";
            btnCapturaManual.Size = new Size(173, 57);
            btnCapturaManual.TabIndex = 2;
            btnCapturaManual.Text = "Captura manual";
            btnCapturaManual.UseVisualStyleBackColor = true;
            btnCapturaManual.Click += btnCapturaManual_Click;
            // 
            // btnFechamento
            // 
            btnFechamento.Location = new Point(12, 75);
            btnFechamento.Name = "btnFechamento";
            btnFechamento.Size = new Size(173, 57);
            btnFechamento.TabIndex = 3;
            btnFechamento.Text = "Captura fechamento de vela";
            btnFechamento.UseVisualStyleBackColor = true;
            btnFechamento.Click += btnFechamento_Click;
            // 
            // timerFechamentoVela
            // 
            timerFechamentoVela.Interval = 120000;
            timerFechamentoVela.Tick += timerFechamentoVela_Tick;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 141);
            Controls.Add(btnFechamento);
            Controls.Add(btnCapturaManual);
            Controls.Add(btnParar);
            Controls.Add(btnIniciar);
            Name = "frmPrincipal";
            Text = "Sistema BOT GRAFICO";
            ResumeLayout(false);
        }

        #endregion

        private Button btnIniciar;
        private System.Windows.Forms.Timer timerCaptura;
        private Button btnParar;
        private Button btnCapturaManual;
        private Button btnFechamento;
        private System.Windows.Forms.Timer timerFechamentoVela;
    }
}
