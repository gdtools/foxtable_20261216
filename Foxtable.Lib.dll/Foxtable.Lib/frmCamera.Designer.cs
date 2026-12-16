namespace Foxtable
{
	// Token: 0x0200000B RID: 11
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
	public partial class frmCamera : global::System.Windows.Forms.Form
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000022C0 File Offset: 0x000004C0
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.components != null)
				{
					this.components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002300 File Offset: 0x00000500
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.picCapture = new global::System.Windows.Forms.PictureBox();
			this.btnCam = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnProperty = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.picCapture).BeginInit();
			base.SuspendLayout();
			this.picCapture.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.picCapture.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.picCapture.Location = new global::System.Drawing.Point(12, 12);
			this.picCapture.Name = "picCapture";
			this.picCapture.Size = new global::System.Drawing.Size(641, 481);
			this.picCapture.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picCapture.TabIndex = 0;
			this.picCapture.TabStop = false;
			this.btnCam.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.btnCam.Location = new global::System.Drawing.Point(12, 508);
			this.btnCam.Name = "btnCam";
			this.btnCam.Size = new global::System.Drawing.Size(75, 23);
			this.btnCam.TabIndex = 2;
			this.btnCam.Text = "照相";
			this.btnCam.UseVisualStyleBackColor = true;
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.Location = new global::System.Drawing.Point(497, 505);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(75, 23);
			this.btnOK.TabIndex = 3;
			this.btnOK.Text = "确定";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.Location = new global::System.Drawing.Point(578, 505);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 4;
			this.btnCancel.Text = "取消";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnProperty.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnProperty.Location = new global::System.Drawing.Point(416, 505);
			this.btnProperty.Name = "btnProperty";
			this.btnProperty.Size = new global::System.Drawing.Size(75, 23);
			this.btnProperty.TabIndex = 5;
			this.btnProperty.Text = "属性";
			this.btnProperty.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(665, 540);
			base.Controls.Add(this.btnProperty);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			base.Controls.Add(this.btnCam);
			base.Controls.Add(this.picCapture);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ｏ\u3000ｏ\u3000０";
			base.ShowIcon = false;
			this.Text = "照相机";
			((global::System.ComponentModel.ISupportInitialize)this.picCapture).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000016 RID: 22
		private global::System.ComponentModel.IContainer components;
	}
}
