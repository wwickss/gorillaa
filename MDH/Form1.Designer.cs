namespace MDH;

partial class Form1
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        zastavky = new System.Windows.Forms.ComboBox();
        comboBox2 = new System.Windows.Forms.ComboBox();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // zastavky
        // 
        zastavky.DisplayMember = "Name";
        zastavky.FormattingEnabled = true;
        zastavky.Location = new System.Drawing.Point(89, 22);
        zastavky.Name = "zastavky";
        zastavky.Size = new System.Drawing.Size(254, 23);
        zastavky.TabIndex = 0;
        zastavky.ValueMember = "Id";
        // 
        // comboBox2
        // 
        comboBox2.FormattingEnabled = true;
        comboBox2.Location = new System.Drawing.Point(89, 69);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new System.Drawing.Size(114, 23);
        comboBox2.TabIndex = 1;
        comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
        // 
        // dataGridView1
        // 
        dataGridView1.Location = new System.Drawing.Point(12, 108);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.Size = new System.Drawing.Size(331, 272);
        dataGridView1.TabIndex = 2;
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Bookman Old Style", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        label1.Location = new System.Drawing.Point(12, 22);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(71, 23);
        label1.TabIndex = 4;
        label1.Text = "Zadání:";
        label1.Click += label1_Click;
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Bookman Old Style", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)238));
        label2.Location = new System.Drawing.Point(12, 70);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(63, 23);
        label2.TabIndex = 5;
        label2.Text = "Linka:";
        label2.Click += label2_Click;
        // 
        // pictureBox1
        // 
        pictureBox1.BackgroundImage = ((System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage"));
        pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        pictureBox1.Location = new System.Drawing.Point(349, 22);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(423, 358);
        pictureBox1.TabIndex = 6;
        pictureBox1.TabStop = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(784, 394);
        Controls.Add(pictureBox1);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(dataGridView1);
        Controls.Add(comboBox2);
        Controls.Add(zastavky);
        Text = "Odjezdy autobusů";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.DataGridView dataGridView1;

    private System.Windows.Forms.ComboBox zastavky;
    private System.Windows.Forms.ComboBox comboBox2;

    #endregion
}