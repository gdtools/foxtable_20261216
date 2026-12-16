using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000374 RID: 884
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3002\u3000 : Form
	{
		// Token: 0x060038A5 RID: 14501 RVA: 0x00193684 File Offset: 0x00191884
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.Oo_.__0Oo0. != null)
				{
					this.Oo_.__0Oo0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x001936C4 File Offset: 0x001918C4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOO_o00._0oo.(new C1Button());
			this.OooOO0oO_O0.0.(new C1Button());
			this.OooOO0oO_O0.0.(new C1ComboBox());
			this.OooOO0oO_O0.0.(new Label());
			base.SuspendLayout();
			this.OOO_o00._0oo.().DialogResult = DialogResult.Cancel;
			this.OOO_o00._0oo.().Location = new Point(138, 73);
			this.OOO_o00._0oo.().Name = "btnCancel";
			this.OOO_o00._0oo.().Size = new Size(75, 23);
			this.OOO_o00._0oo.().TabIndex = 12;
			this.OOO_o00._0oo.().Tag = "";
			this.OOO_o00._0oo.().Text = "取消";
			this.OOO_o00._0oo.().UseVisualStyleBackColor = true;
			this.OooOO0oO_O0.0.().Location = new Point(57, 73);
			this.OooOO0oO_O0.0.().Name = "btnOK";
			this.OooOO0oO_O0.0.().Size = new Size(75, 23);
			this.OooOO0oO_O0.0.().TabIndex = 11;
			this.OooOO0oO_O0.0.().Text = "确定";
			this.OooOO0oO_O0.0.().UseVisualStyleBackColor = true;
			this.OooOO0oO_O0.0.().Location = new Point(14, 36);
			this.OooOO0oO_O0.0.().Name = "ComboBox1";
			this.OooOO0oO_O0.0.().Size = new Size(243, 20);
			this.OooOO0oO_O0.0.().TabIndex = 10;
			this.OooOO0oO_O0.0.().AutoSize = true;
			this.OooOO0oO_O0.0.().Location = new Point(14, 15);
			this.OooOO0oO_O0.0.().Name = "Label1";
			this.OooOO0oO_O0.0.().Size = new Size(59, 12);
			this.OooOO0oO_O0.0.().TabIndex = 9;
			this.OooOO0oO_O0.0.().Text = "设置名称:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(272, 114);
			base.Controls.Add(this.OOO_o00._0oo.());
			base.Controls.Add(this.OooOO0oO_O0.0.());
			base.Controls.Add(this.OooOO0oO_O0.0.());
			base.Controls.Add(this.OooOO0oO_O0.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O...0..0";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "保存设置";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00193945 File Offset: 0x00191B45
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OooOO0oO_O0.0.;
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x0019394D File Offset: 0x00191B4D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OooOO0oO_O0.0. = A_0;
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00193956 File Offset: 0x00191B56
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_Oo0.0_OO_OoO.;
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00193960 File Offset: 0x00191B60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oooo0_O_.O_.);
			C1Button o_Oo0.0_OO_OoO. = this.O_Oo0.0_OO_OoO.;
			if (o_Oo0.0_OO_OoO. != null)
			{
				o_Oo0.0_OO_OoO..Click -= value;
			}
			this.O_Oo0.0_OO_OoO. = A_0;
			o_Oo0.0_OO_OoO. = this.O_Oo0.0_OO_OoO.;
			if (o_Oo0.0_OO_OoO. != null)
			{
				o_Oo0.0_OO_OoO..Click += value;
			}
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x001939A3 File Offset: 0x00191BA3
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo_.__0Oo0.;
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x001939AB File Offset: 0x00191BAB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.Oo_.__0Oo0. = A_0;
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x001939B4 File Offset: 0x00191BB4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo_.__0Oo0.;
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x001939BC File Offset: 0x00191BBC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo_.__0Oo0. = A_0;
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x001939C8 File Offset: 0x00191BC8
		public O\u3002\u3000\u3002\u3002\u3000(Table A_0, string A_1, ExtendTablePropertyTypeEnum A_2)
		{
			base.FormClosed += this.Oooo0_O_.O_.;
			this.OooOO0oO_O0.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.Oo_.__0Oo0. = A_0;
			this.Oo_.__0Oo0. = A_1;
			this.Oo_.__0Oo0. = A_2;
			foreach (DataRow dataRow in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Select("[Table] = '" + A_0.DataTable.Name + "' And [Type] = " + Conversions.ToString((int)A_2), "", DataViewRowState.CurrentRows))
			{
				this.OooOO0oO_O0.0.().Items.Add(dataRow["Name"].ToString());
			}
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00193A94 File Offset: 0x00191C94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.OooOO0oO_O0.0.().Text.Trim(), "", true) != 0)
			{
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
				DataRow dataRow = dataTable.Rows.Find(new object[]
				{
					this.Oo_.__0Oo0..DataTable.Name,
					this.OooOO0oO_O0.0.().Text.Trim(),
					this.Oo_.__0Oo0.
				});
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["Table"] = this.Oo_.__0Oo0..DataTable.Name;
					dataRow["Type"] = this.Oo_.__0Oo0.;
					dataRow["Name"] = this.OooOO0oO_O0.0.().Text.Trim();
					dataTable.Rows.Add(dataRow);
				}
				else if (MessageBox.Show("设置" + this.OooOO0oO_O0.0.().Text.Trim() + "已经存在，是否覆盖？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					return;
				}
				dataRow["Property"] = this.Oo_.__0Oo0.;
				OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00193BCE File Offset: 0x00191DCE
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400172B RID: 5931
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400172C RID: 5932
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400172D RID: 5933
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400172E RID: 5934
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400172F RID: 5935
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001730 RID: 5936
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001731 RID: 5937
		private ExtendTablePropertyTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001732 RID: 5938
		private string <<EMPTY_NAME>>;
	}
}
