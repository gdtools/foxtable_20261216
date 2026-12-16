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
	// Token: 0x020000C8 RID: 200
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class O\u3002\u3002 : Form
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x0003E0F4 File Offset: 0x0003C2F4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0.Oo. != null)
				{
					this.o0.Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0003E134 File Offset: 0x0003C334
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_O.O_o_oO.(new C1Button());
			this.oo0O.o_o_oo_.(new C1Button());
			this.O0o_O._Oo_oOO.(new Label());
			this.O0.__O.(new Label());
			this.oo0O.o_o_oo_.(new C1ComboBox());
			this.O0.__O.(new C1ComboBox());
			((ISupportInitialize)this.OO00oO_.__0oO.()).BeginInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).BeginInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).BeginInit();
			((ISupportInitialize)this.O_O.O_o_oO.()).BeginInit();
			base.SuspendLayout();
			this.OO00oO_.__0oO.().DialogResult = DialogResult.Cancel;
			this.OO00oO_.__0oO.().ImageAlign = ContentAlignment.MiddleLeft;
			this.OO00oO_.__0oO.().Location = new Point(178, 110);
			this.OO00oO_.__0oO.().Name = "btnCancel";
			this.OO00oO_.__0oO.().Size = new Size(75, 23);
			this.OO00oO_.__0oO.().TabIndex = 31;
			this.OO00oO_.__0oO.().Text = "取消";
			this.OO00oO_.__0oO.().UseVisualStyleBackColor = true;
			this.oo0O.o_o_oo_.().ImageAlign = ContentAlignment.MiddleLeft;
			this.oo0O.o_o_oo_.().Location = new Point(82, 110);
			this.oo0O.o_o_oo_.().Name = "btnOK";
			this.oo0O.o_o_oo_.().Size = new Size(75, 23);
			this.oo0O.o_o_oo_.().TabIndex = 28;
			this.oo0O.o_o_oo_.().Text = "筛选";
			this.oo0O.o_o_oo_.().UseVisualStyleBackColor = true;
			this.O_O.O_o_oO.().AutoSize = true;
			this.O_O.O_o_oO.().Location = new Point(32, 61);
			this.O_O.O_o_oO.().Margin = new Padding(2, 0, 2, 0);
			this.O_O.O_o_oO.().Name = "Label2";
			this.O_O.O_o_oO.().Size = new Size(35, 12);
			this.O_O.O_o_oO.().TabIndex = 29;
			this.O_O.O_o_oO.().Text = "下级:";
			this.oo0O.o_o_oo_.().AutoSize = true;
			this.oo0O.o_o_oo_.().Location = new Point(32, 24);
			this.oo0O.o_o_oo_.().Margin = new Padding(2, 0, 2, 0);
			this.oo0O.o_o_oo_.().Name = "Label1";
			this.oo0O.o_o_oo_.().Size = new Size(35, 12);
			this.oo0O.o_o_oo_.().TabIndex = 27;
			this.oo0O.o_o_oo_.().Text = "上级:";
			this.oo0O.o_o_oo_.().AllowSpinLoop = false;
			this.oo0O.o_o_oo_.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.oo0O.o_o_oo_.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.oo0O.o_o_oo_.().Cursor = Cursors.Arrow;
			this.oo0O.o_o_oo_.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo0O.o_o_oo_.().GapHeight = 0;
			this.oo0O.o_o_oo_.().ImagePadding = new Padding(0);
			this.oo0O.o_o_oo_.().ItemsDisplayMember = "";
			this.oo0O.o_o_oo_.().ItemsValueMember = "";
			this.oo0O.o_o_oo_.().Location = new Point(72, 58);
			this.oo0O.o_o_oo_.().Name = "cmbChildCol";
			this.oo0O.o_o_oo_.().Size = new Size(241, 19);
			this.oo0O.o_o_oo_.().TabIndex = 24;
			this.oo0O.o_o_oo_.().Tag = null;
			this.O_O.O_o_oO.().AllowSpinLoop = false;
			this.O_O.O_o_oO.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.O_O.O_o_oO.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.O_O.O_o_oO.().Cursor = Cursors.Arrow;
			this.O_O.O_o_oO.().DropDownStyle = DropDownStyle.DropDownList;
			this.O_O.O_o_oO.().GapHeight = 0;
			this.O_O.O_o_oO.().ImagePadding = new Padding(0);
			this.O_O.O_o_oO.().ItemsDisplayMember = "";
			this.O_O.O_o_oO.().ItemsValueMember = "";
			this.O_O.O_o_oO.().Location = new Point(72, 21);
			this.O_O.O_o_oO.().Name = "cmbParentCol";
			this.O_O.O_o_oO.().Size = new Size(241, 19);
			this.O_O.O_o_oO.().TabIndex = 23;
			this.O_O.O_o_oO.().Tag = null;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(334, 155);
			base.Controls.Add(this.OO00oO_.__0oO.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.O_O.O_o_oO.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.oo0O.o_o_oo_.());
			base.Controls.Add(this.O_O.O_o_oO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.00...o";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "循环引用筛选";
			((ISupportInitialize)this.OO00oO_.__0oO.()).EndInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).EndInit();
			((ISupportInitialize)this.oo0O.o_o_oo_.()).EndInit();
			((ISupportInitialize)this.O_O.O_o_oO.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0003E636 File Offset: 0x0003C836
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0003E63E File Offset: 0x0003C83E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0003E647 File Offset: 0x0003C847
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0003E650 File Offset: 0x0003C850
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooOOO.o.);
			C1Button o0.__O. = this.O0.__O.;
			if (o0.__O. != null)
			{
				o0.__O..Click -= value;
			}
			this.O0.__O. = A_0;
			o0.__O. = this.O0.__O.;
			if (o0.__O. != null)
			{
				o0.__O..Click += value;
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0003E693 File Offset: 0x0003C893
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0003E69B File Offset: 0x0003C89B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0003E6A4 File Offset: 0x0003C8A4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0003E6AC File Offset: 0x0003C8AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0.__O. = A_0;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003E6B5 File Offset: 0x0003C8B5
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0o_O._Oo_oOO.;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0003E6BD File Offset: 0x0003C8BD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0o_O._Oo_oOO. = A_0;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0003E6C6 File Offset: 0x0003C8C6
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O0.__O.;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0003E6CE File Offset: 0x0003C8CE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O0.__O. = A_0;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0003E6D8 File Offset: 0x0003C8D8
		public O\u3002\u3002(Table A_0)
		{
			base.Load += this.OO00oO_.__0oO.;
			base.FormClosed += this.oooOOO.o.;
			this.O0o_O._Oo_oOO. = new Dictionary<string, string>();
			this.oo0O.o_o_oo_.();
			this.o0.Oo. = A_0;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0003E728 File Offset: 0x0003C928
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			C1ComboBox[] array = new C1ComboBox[]
			{
				this.O_O.O_o_oO.(),
				this.oo0O.o_o_oo_.()
			};
			try
			{
				foreach (DataCol dataCol in this.o0.Oo..DataTable.DataCols)
				{
					string text = dataCol.Name;
					if (Operators.CompareString(dataCol.Caption, "", true) > 0 && !this.O0o_O._Oo_oOO..ContainsKey(dataCol.Caption))
					{
						this.O0o_O._Oo_oOO..Add(dataCol.Caption, dataCol.Name);
						text = dataCol.Caption;
					}
					C1ComboBox[] array2 = array;
					checked
					{
						for (int i = 0; i < array2.Length; i++)
						{
							array2[i].Items.Add(text);
						}
					}
					if (Operators.CompareString(text, this.o0.Oo..O00._00., true) == 0)
					{
						this.O_O.O_o_oO.().SelectedIndex = this.O_O.O_o_oO.().Items.Count - 1;
					}
					if (Operators.CompareString(text, this.o0.Oo..O.oo_oOO_O., true) == 0)
					{
						this.oo0O.o_o_oo_.().SelectedIndex = this.oo0O.o_o_oo_.().Items.Count - 1;
					}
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

		// Token: 0x060008FF RID: 2303 RVA: 0x0003E890 File Offset: 0x0003CA90
		private string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (this.O0o_O._Oo_oOO..ContainsKey(A_0))
			{
				result = this.O0o_O._Oo_oOO.[A_0];
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0003E8C0 File Offset: 0x0003CAC0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O_O.O_o_oO.().SelectedItem != null && this.oo0O.o_o_oo_.().SelectedItem != null)
			{
				this.o0.Oo..O00._00. = this.O_O.O_o_oO.().SelectedItem.ToString();
				this.o0.Oo..O.oo_oOO_O. = this.oo0O.o_o_oo_.().SelectedItem.ToString();
				this.o0.Oo..NeedSaveSetting = true;
				this.o0.Oo..LoopFilter(this.O_O.O_o_oO.().SelectedItem.ToString(), this.oo0O.o_o_oo_.().SelectedItem.ToString());
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0003E95E File Offset: 0x0003CB5E
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000322 RID: 802
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000323 RID: 803
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000324 RID: 804
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000325 RID: 805
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000326 RID: 806
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000327 RID: 807
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000328 RID: 808
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000329 RID: 809
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400032A RID: 810
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
