namespace TouchRemote
{
  partial class OptionsForm
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
      this.exitButton = new System.Windows.Forms.Button();
      this.activeCB = new System.Windows.Forms.ComboBox();
      this.returnButton = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // exitButton
      // 
      this.exitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.exitButton.Location = new System.Drawing.Point(6, 93);
      this.exitButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
      this.exitButton.Name = "exitButton";
      this.exitButton.Size = new System.Drawing.Size(108, 48);
      this.exitButton.TabIndex = 0;
      this.exitButton.Text = "Exit";
      this.exitButton.UseVisualStyleBackColor = true;
      this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
      // 
      // activeCB
      // 
      this.activeCB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.activeCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.activeCB.FormattingEnabled = true;
      this.activeCB.Location = new System.Drawing.Point(6, 6);
      this.activeCB.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
      this.activeCB.Name = "activeCB";
      this.activeCB.Size = new System.Drawing.Size(108, 37);
      this.activeCB.TabIndex = 1;
      this.activeCB.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
      // 
      // returnButton
      // 
      this.returnButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.returnButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.returnButton.Location = new System.Drawing.Point(6, 41);
      this.returnButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
      this.returnButton.Name = "returnButton";
      this.returnButton.Size = new System.Drawing.Size(108, 48);
      this.returnButton.TabIndex = 0;
      this.returnButton.Text = "Return";
      this.returnButton.UseVisualStyleBackColor = true;
      this.returnButton.Click += new System.EventHandler(this.returnButton_Click);
      // 
      // OptionsForm
      // 
      this.AcceptButton = this.returnButton;
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.CancelButton = this.returnButton;
      this.ClientSize = new System.Drawing.Size(124, 175);
      this.ControlBox = false;
      this.Controls.Add(this.activeCB);
      this.Controls.Add(this.returnButton);
      this.Controls.Add(this.exitButton);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
      this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "OptionsForm";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "OptionsForm";
      this.Load += new System.EventHandler(this.OptionsForm_Load);
      this.ResizeEnd += new System.EventHandler(this.OptionsForm_ResizeEnd);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Button exitButton;
    private System.Windows.Forms.ComboBox activeCB;
    private System.Windows.Forms.Button returnButton;
  }
}