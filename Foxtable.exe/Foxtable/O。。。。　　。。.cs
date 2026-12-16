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
	// Token: 0x02000344 RID: 836
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x06003315 RID: 13077 RVA: 0x0015CC54 File Offset: 0x0015AE54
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

		// Token: 0x06003316 RID: 13078 RVA: 0x0015CC94 File Offset: 0x0015AE94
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

		// Token: 0x06003317 RID: 13079 RVA: 0x0015D010 File Offset: 0x0015B210
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x0015D018 File Offset: 0x0015B218
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.O_.Oo. = A_0;
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x0015D021 File Offset: 0x0015B221
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x0015D02C File Offset: 0x0015B22C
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

		// Token: 0x0600331B RID: 13083 RVA: 0x0015D06F File Offset: 0x0015B26F
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x0015D077 File Offset: 0x0015B277
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.O_.Oo. = A_0;
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x0015D080 File Offset: 0x0015B280
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_.Oo.;
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x0015D088 File Offset: 0x0015B288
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

		// Token: 0x0600331F RID: 13087 RVA: 0x0015D0CB File Offset: 0x0015B2CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0O_o__0oo.0.;
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x0015D0D3 File Offset: 0x0015B2D3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo0O_o__0oo.0. = A_0;
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x0015D0DC File Offset: 0x0015B2DC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O_O__O_0O.O.;
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x0015D0E4 File Offset: 0x0015B2E4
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

		// Token: 0x06003323 RID: 13091 RVA: 0x0015D127 File Offset: 0x0015B327
		public O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002()
		{
			base.FormClosed += this.O_o_O0O0__Oo.O.;
			this.o.0_O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x0015D15C File Offset: 0x0015B35C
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

		// Token: 0x06003325 RID: 13093 RVA: 0x0015D248 File Offset: 0x0015B448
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

		// Token: 0x06003326 RID: 13094 RVA: 0x0015D2F8 File Offset: 0x0015B4F8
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

		// Token: 0x06003327 RID: 13095 RVA: 0x0015D370 File Offset: 0x0015B570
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

		// Token: 0x06003328 RID: 13096 RVA: 0x0015D400 File Offset: 0x0015B600
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001479 RID: 5241
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400147A RID: 5242
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x0400147B RID: 5243
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400147C RID: 5244
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400147D RID: 5245
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400147E RID: 5246
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400147F RID: 5247
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001480 RID: 5248
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001481 RID: 5249
		internal DataSet <<EMPTY_NAME>>;
	}
}
