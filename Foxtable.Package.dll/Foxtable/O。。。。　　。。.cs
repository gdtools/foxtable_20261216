using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000335 RID: 821
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x060030F6 RID: 12534 RVA: 0x0013D65C File Offset: 0x0013B85C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_.Oo. != null)
				{
					this.O_.Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0013D69C File Offset: 0x0013B89C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.0_O_.(new OpenFileDialog());
			this.O00.0OO_0Oo_O0.(new C1Button());
			this.O_.Oo.(new C1FlexGrid());
			this.O_.Oo.(new C1ComboBox());
			this.o.0_O_.(new C1Button());
			this.O0.OO0.(new C1Button());
			((ISupportInitialize)this.o.0_O_.()).BeginInit();
			base.SuspendLayout();
			this.o.0_O_.().Filter = "XML文件(*.xml)|*.XML";
			this.Oo0O.OO_.().Location = new Point(21, 422);
			this.Oo0O.OO_.().Name = "Button1";
			this.Oo0O.OO_.().Size = new Size(75, 23);
			this.Oo0O.OO_.().TabIndex = 2;
			this.Oo0O.OO_.().Text = "删除列";
			this.Oo0O.OO_.().UseVisualStyleBackColor = true;
			this.o.0_O_.().AllowDragging = AllowDraggingEnum.None;
			this.o.0_O_.().AllowEditing = false;
			this.o.0_O_.().AllowSorting = AllowSortingEnum.None;
			this.o.0_O_.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.o.0_O_.().Location = new Point(21, 57);
			this.o.0_O_.().Name = "Grid";
			this.o.0_O_.().Rows.Count = 1;
			this.o.0_O_.().Rows.DefaultSize = 20;
			this.o.0_O_.().SelectionMode = SelectionModeEnum.ColumnRange;
			this.o.0_O_.().Size = new Size(646, 345);
			this.o.0_O_.().TabIndex = 1;
			this.o.0_O_.().DropDownStyle = DropDownStyle.DropDownList;
			this.o.0_O_.().Location = new Point(21, 21);
			this.o.0_O_.().Name = "lstTables";
			this.o.0_O_.().Size = new Size(374, 20);
			this.o.0_O_.().TabIndex = 0;
			this.O.OooOO0.().DialogResult = DialogResult.Cancel;
			this.O.OooOO0.().Location = new Point(592, 422);
			this.O.OooOO0.().Name = "Button3";
			this.O.OooOO0.().Size = new Size(75, 23);
			this.O.OooOO0.().TabIndex = 4;
			this.O.OooOO0.().Text = "取消";
			this.O.OooOO0.().UseVisualStyleBackColor = true;
			this.O_o_O0O0__Oo.O.().Location = new Point(507, 422);
			this.O_o_O0O0__Oo.O.().Name = "Button2";
			this.O_o_O0O0__Oo.O.().Size = new Size(75, 23);
			this.O_o_O0O0__Oo.O.().TabIndex = 3;
			this.O_o_O0O0__Oo.O.().Text = "确定";
			this.O_o_O0O0__Oo.O.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(694, 464);
			base.Controls.Add(this.Oo0O.OO_.());
			base.Controls.Add(this.o.0_O_.());
			base.Controls.Add(this.o.0_O_.());
			base.Controls.Add(this.O.OooOO0.());
			base.Controls.Add(this.O_o_O0O0__Oo.O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O....ooo";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "导入";
			((ISupportInitialize)this.o.0_O_.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0013DA18 File Offset: 0x0013BC18
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0013DA20 File Offset: 0x0013BC20
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.O_.Oo. = A_0;
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0013DA29 File Offset: 0x0013BC29
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x0013DA34 File Offset: 0x0013BC34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.OooOO0.);
			C1Button o_.Oo. = this.O_.Oo.;
			if (o_.Oo. != null)
			{
				o_.Oo..Click -= value;
			}
			this.O_.Oo. = A_0;
			o_.Oo. = this.O_.Oo.;
			if (o_.Oo. != null)
			{
				o_.Oo..Click += value;
			}
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0013DA77 File Offset: 0x0013BC77
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0013DA7F File Offset: 0x0013BC7F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.O_.Oo. = A_0;
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0013DA88 File Offset: 0x0013BC88
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0013DA90 File Offset: 0x0013BC90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O0.OO0.);
			C1ComboBox o_.Oo. = this.O_.Oo.;
			if (o_.Oo. != null)
			{
				o_.Oo..SelectedIndexChanged -= value;
			}
			this.O_.Oo. = A_0;
			o_.Oo. = this.O_.Oo.;
			if (o_.Oo. != null)
			{
				o_.Oo..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x0013DAD3 File Offset: 0x0013BCD3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0O_o__0oo.0.;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0013DADB File Offset: 0x0013BCDB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo0O_o__0oo.0. = A_0;
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x0013DAE4 File Offset: 0x0013BCE4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O_O__O_0O.O.;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0013DAEC File Offset: 0x0013BCEC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_o_O0O0__Oo.O.);
			C1Button c1Button = this.o_O_O__O_0O.O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_O_O__O_0O.O. = A_0;
			c1Button = this.o_O_O__O_0O.O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0013DB2F File Offset: 0x0013BD2F
		public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002()
		{
			base.FormClosed += this.O_o_O0O0__Oo.O.;
			this.o.0_O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0013DB64 File Offset: 0x0013BD64
		internal bool <<EMPTY_NAME>>()
		{
			this.O_.Oo. = new DataSet();
			this.O_.Oo..ReadXml(this.O.o_o_oOoOo_0.);
			bool result;
			if (this.O_.Oo..Tables.Count > 0)
			{
				this.o.0_O_.().Items.Add("请选择要导入的表...");
				try
				{
					foreach (object obj in this.O_.Oo..Tables)
					{
						DataTable dataTable = (DataTable)obj;
						this.o.0_O_.().Items.Add(dataTable.TableName);
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (this.o.0_O_.().Items.Count == 2)
				{
					this.o.0_O_.().SelectedIndex = 1;
				}
				else
				{
					this.o.0_O_.().SelectedIndex = 0;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0013DC50 File Offset: 0x0013BE50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.0_O_.().SelectedIndex == 0)
			{
				this.o.0_O_.().DataSource = null;
				return;
			}
			this.o.0_O_.().DataSource = this.O_.Oo..Tables[this.o.0_O_.().SelectedItem.ToString()];
			for (int i = this.o.0_O_.().Cols.Count - 1; i >= 1; i += -1)
			{
				if (O__OO0__O.oO0.o0O..Contains(this.o.0_O_.().Cols[i].Name))
				{
					this.o.0_O_.().Cols.Remove(i);
				}
			}
			this.o.0_O_.().AutoSizeCols();
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x0013DD00 File Offset: 0x0013BF00
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.0_O_.().Col >= this.o.0_O_.().Cols.Fixed)
			{
				int leftCol = this.o.0_O_.().Selection.LeftCol;
				int rightCol = this.o.0_O_.().Selection.RightCol;
				int num = leftCol;
				int num2 = rightCol;
				for (int i = num; i <= num2; i++)
				{
					this.o.0_O_.().Cols.Remove(leftCol);
				}
			}
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x0013DD78 File Offset: 0x0013BF78
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.0_O_.().SelectedIndex >= 1)
			{
				try
				{
					this.Cursor = Cursors.WaitCursor;
					if (OooOOoOOo.o0oo.0O00_o.(this.o.0_O_.(), this.o.0_O_.().SelectedItem.ToString()))
					{
						base.DialogResult = DialogResult.OK;
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					this.Cursor = Cursors.Default;
				}
			}
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x0013DE08 File Offset: 0x0013C008
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040013A9 RID: 5033
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040013AA RID: 5034
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x040013AB RID: 5035
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013AC RID: 5036
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040013AD RID: 5037
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040013AE RID: 5038
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013AF RID: 5039
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013B0 RID: 5040
		internal string <<EMPTY_NAME>>;

		// Token: 0x040013B1 RID: 5041
		internal DataSet <<EMPTY_NAME>>;
	}
}
