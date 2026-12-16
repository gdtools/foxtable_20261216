using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000063 RID: 99
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06000348 RID: 840 RVA: 0x0000A1AC File Offset: 0x000083AC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_o0o._00. != null)
				{
					this.O_o0o._00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000A1EC File Offset: 0x000083EC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0OOO0O_._0___.(new C1Button());
			this.o0__.__.(new C1Button());
			this.O0.o0_0_.(new C1ComboBox());
			this.o.o00_.(new C1ComboBox());
			this.O0.o0_0_.(new Label());
			this.o.o00_.(new Label());
			base.SuspendLayout();
			this.o0__.__.().Location = new Point(60, 95);
			this.o0__.__.().Name = "Button1";
			this.o0__.__.().Size = new Size(75, 23);
			this.o0__.__.().TabIndex = 0;
			this.o0__.__.().Text = "确定";
			this.o0__.__.().UseVisualStyleBackColor = true;
			this.O0OOO0O_._0___.().DialogResult = DialogResult.Cancel;
			this.O0OOO0O_._0___.().Location = new Point(141, 95);
			this.O0OOO0O_._0___.().Name = "Button2";
			this.O0OOO0O_._0___.().Size = new Size(75, 23);
			this.O0OOO0O_._0___.().TabIndex = 1;
			this.O0OOO0O_._0___.().Text = "取消";
			this.O0OOO0O_._0___.().UseVisualStyleBackColor = true;
			this.o0__.__.().DropDownStyle = DropDownStyle.DropDownList;
			this.o0__.__.().Location = new Point(68, 20);
			this.o0__.__.().Name = "ComboBox1";
			this.o0__.__.().Size = new Size(171, 20);
			this.o0__.__.().TabIndex = 2;
			this.O0OOO0O_._0___.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0OOO0O_._0___.().Location = new Point(68, 47);
			this.O0OOO0O_._0___.().Name = "ComboBox2";
			this.O0OOO0O_._0___.().Size = new Size(171, 20);
			this.O0OOO0O_._0___.().TabIndex = 3;
			this.O0OOO0O_._0___.().AutoSize = true;
			this.O0OOO0O_._0___.().Location = new Point(15, 24);
			this.O0OOO0O_._0___.().Name = "Label1";
			this.O0OOO0O_._0___.().Size = new Size(47, 12);
			this.O0OOO0O_._0___.().TabIndex = 4;
			this.O0OOO0O_._0___.().Text = "选择表:";
			this.o0__.__.().AutoSize = true;
			this.o0__.__.().Location = new Point(15, 51);
			this.o0__.__.().Name = "Label2";
			this.o0__.__.().Size = new Size(47, 12);
			this.o0__.__.().TabIndex = 5;
			this.o0__.__.().Text = "选择列:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(269, 131);
			base.Controls.Add(this.o0__.__.());
			base.Controls.Add(this.O0OOO0O_._0___.());
			base.Controls.Add(this.O0OOO0O_._0___.());
			base.Controls.Add(this.o0__.__.());
			base.Controls.Add(this.O0OOO0O_._0___.());
			base.Controls.Add(this.o0__.__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.O.o.o.";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "来自于列";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000A553 File Offset: 0x00008753
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o00_.;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000A55C File Offset: 0x0000875C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0o0oOoO.);
			C1Button c1Button = this.o.o00_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o00_. = A_0;
			c1Button = this.o.o00_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000A59F File Offset: 0x0000879F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.o0_0_.;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000A5A7 File Offset: 0x000087A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0.o0_0_. = A_0;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000A5B0 File Offset: 0x000087B0
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o.o00_.;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000A5B8 File Offset: 0x000087B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O0o.0.);
			C1ComboBox c1ComboBox = this.o.o00_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o.o00_. = A_0;
			c1ComboBox = this.o.o00_.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000A5FB File Offset: 0x000087FB
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0.o0_0_.;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000A603 File Offset: 0x00008803
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0.o0_0_. = A_0;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000A60C File Offset: 0x0000880C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o00_.;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000A614 File Offset: 0x00008814
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o00_. = A_0;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000A61D File Offset: 0x0000881D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.o0_0_.;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000A625 File Offset: 0x00008825
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0.o0_0_. = A_0;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000A630 File Offset: 0x00008830
		public O\u3002\u3000\u3002\u3000()
		{
			base.Load += this.o_0_.o_.;
			base.FormClosed += this.O.0o0oOoO.;
			this.O0OOO0O_._0___.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000A684 File Offset: 0x00008884
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					this.o0__.__.().Items.Add(dataTable.Name);
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.o0__.__.().SelectedIndex = 0;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000A6EC File Offset: 0x000088EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0__.__.().SelectedItem != null)
			{
				DataTable dataTable = OO_00oOO.DataTables[this.o0__.__.().SelectedItem.ToString()];
				this.O0OOO0O_._0___.().Items.Clear();
				try
				{
					foreach (DataCol dataCol in dataTable.DataCols)
					{
						this.O0OOO0O_._0___.().Items.Add(dataCol.Name);
					}
				}
				finally
				{
					IEnumerator<DataCol> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000A784 File Offset: 0x00008984
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0__.__.().SelectedItem != null && this.O0OOO0O_._0___.().SelectedItem != null)
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000A7A7 File Offset: 0x000089A7
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000097 RID: 151
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000098 RID: 152
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000099 RID: 153
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400009A RID: 154
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400009B RID: 155
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400009C RID: 156
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400009D RID: 157
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
