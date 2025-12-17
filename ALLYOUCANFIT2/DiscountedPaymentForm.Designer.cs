namespace ALLYOUCANFIT2
{
    partial class DiscountedPaymentForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiscountedPaymentForm));
            bindingSource1 = new BindingSource(components);
            listBox1 = new ListBox();
            checkOutBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(67, 190);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(343, 324);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // checkOutBtn
            // 
            checkOutBtn.Location = new Point(137, 560);
            checkOutBtn.Name = "checkOutBtn";
            checkOutBtn.Size = new Size(184, 61);
            checkOutBtn.TabIndex = 1;
            checkOutBtn.Text = "CHECKOUT";
            checkOutBtn.UseVisualStyleBackColor = true;
            checkOutBtn.Click += button1_Click;
            // 
            // DiscountedPaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(482, 726);
            Controls.Add(checkOutBtn);
            Controls.Add(listBox1);
            Name = "DiscountedPaymentForm";
            Text = "DiscountedPaymentForm";
            Load += DiscountedPaymentForm_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource bindingSource1;
        private ListBox listBox1;
        private Button checkOutBtn;
    }
}