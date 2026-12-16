using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000393 RID: 915
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000 : Form
	{
		// Token: 0x06003C07 RID: 15367 RVA: 0x001B3BD6 File Offset: 0x001B1DD6
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.oo0oOO0.Oo0o0_. != null)
			{
				this.oo0oOO0.Oo0o0_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x001B3BF8 File Offset: 0x001B1DF8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo.0oO0__0O.(new C1FlexGrid());
			this.oo.0oO0__0O.(new C1Button());
			this.oo.0oO0__0O.(new O__OO_OOO_());
			this.oo.0oO0__0O.(new SplitContainer());
			((ISupportInitialize)this.O.__oOo.()).BeginInit();
			((ISupportInitialize)this.O.__oOo.()).BeginInit();
			((ISupportInitialize)this.O.__oOo.()).BeginInit();
			this.O.__oOo.().Panel1.SuspendLayout();
			this.O.__oOo.().Panel2.SuspendLayout();
			this.O.__oOo.().SuspendLayout();
			base.SuspendLayout();
			this.O.__oOo.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.O.__oOo.().Dock = DockStyle.Fill;
			this.O.__oOo.().Location = new Point(0, 0);
			this.O.__oOo.().Name = "C1FlexGrid1";
			this.O.__oOo.().Rows.DefaultSize = 19;
			this.O.__oOo.().Size = new Size(712, 373);
			this.O.__oOo.().TabIndex = 0;
			this.O.__oOo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O.__oOo.().Location = new Point(639, 552);
			this.O.__oOo.().Name = "btnRefresh";
			this.O.__oOo.().Size = new Size(75, 23);
			this.O.__oOo.().TabIndex = 2;
			this.O.__oOo.().Text = "刷新";
			this.O.__oOo.().UseVisualStyleBackColor = true;
			this.O.__oOo.().AllowDrop = true;
			this.O.__oOo.().Dock = DockStyle.Fill;
			this.O.__oOo.().Location = new Point(0, 0);
			this.O.__oOo.().Name = "TextBox1";
			this.O.__oOo.().Size = new Size(712, 147);
			this.O.__oOo.().TabIndex = 3;
			this.O.__oOo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O.__oOo.().FixedPanel = FixedPanel.Panel2;
			this.O.__oOo.().Location = new Point(7, 12);
			this.O.__oOo.().Name = "SplitContainer1";
			this.O.__oOo.().Orientation = Orientation.Horizontal;
			this.O.__oOo.().Panel1.Controls.Add(this.O.__oOo.());
			this.O.__oOo.().Panel2.Controls.Add(this.O.__oOo.());
			this.O.__oOo.().Size = new Size(712, 524);
			this.O.__oOo.().SplitterDistance = 373;
			this.O.__oOo.().TabIndex = 4;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(726, 587);
			base.Controls.Add(this.O.__oOo.());
			base.Controls.Add(this.O.__oOo.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmOuterTablePreview";
			base.ShowIcon = false;
			this.Text = "预览";
			((ISupportInitialize)this.O.__oOo.()).EndInit();
			((ISupportInitialize)this.O.__oOo.()).EndInit();
			this.O.__oOo.().Panel1.ResumeLayout(false);
			this.O.__oOo.().Panel2.ResumeLayout(false);
			((ISupportInitialize)this.O.__oOo.()).EndInit();
			this.O.__oOo.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x001B3F54 File Offset: 0x001B2154
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x001B3F5C File Offset: 0x001B215C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x001B3F65 File Offset: 0x001B2165
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x001B3F70 File Offset: 0x001B2170
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.__oOo.);
			C1Button c1Button = this.oo.0oO0__0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo.0oO0__0O. = A_0;
			c1Button = this.oo.0oO0__0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x001B3FB3 File Offset: 0x001B21B3
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x001B3FBB File Offset: 0x001B21BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x001B3FC4 File Offset: 0x001B21C4
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x001B3FCC File Offset: 0x001B21CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x001B3FD8 File Offset: 0x001B21D8
		public O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(OleDbConnection A_0, string A_1, OO00OOO A_2 = null)
		{
			base.FormClosed += this.O.__oOo.;
			this.O__OO.Oo_O_0_.();
			this.O.__oOo.().O0o_.00_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo0oOO0.Oo0o0_. = A_0;
			this.oo0oOO0.Oo0o0_. = A_2;
			this.O.__oOo.().Text = A_1;
			this.oo.0oO0__0O.();
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x001B4044 File Offset: 0x001B2244
		private void <<EMPTY_NAME>>()
		{
			DataTable dataTable = new DataTable();
			try
			{
				if (this.oo0oOO0.Oo0o0_. != null)
				{
					string selectCommandText = OooOOoOOo.OoO_0_OoO_._.(this.oo0oOO0.Oo0o0_., this.O.__oOo.().Text, false);
					new OleDbDataAdapter(selectCommandText, this.oo0oOO0.Oo0o0_.).Fill(dataTable);
					try
					{
						foreach (object obj in dataTable.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							if (dataColumn.ColumnName.StartsWith("~TMPCLP"))
							{
								dataColumn.Caption = dataColumn.ColumnName.Substring(7);
							}
						}
						goto IL_100;
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				HttpClient httpClient = this.oo0oOO0.Oo0o0_..o_.O0O_O0o0.();
				httpClient.FormData["Action"] = 2.ToString();
				httpClient.Select = OooOOoOOo.OoO_0_OoO_._.(this.oo0oOO0.Oo0o0_..Oo.o00., this.O.__oOo.().Text, false);
				httpClient.FormData["IgnoreSchema"] = "True";
				dataTable = httpClient.GetBaseDataTable();
				httpClient.Reset();
				IL_100:
				C1FlexGrid c1FlexGrid = this.O.__oOo.();
				c1FlexGrid.AutoResize = true;
				c1FlexGrid.DataSource = dataTable;
				int num = c1FlexGrid.Cols.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (c1FlexGrid.Cols[i].DataType == typeof(double) || c1FlexGrid.Cols[i].DataType == typeof(decimal) || c1FlexGrid.Cols[i].DataType == typeof(decimal))
					{
						c1FlexGrid.Cols[i].Format = "#0.####";
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				if (this.oo0oOO0.Oo0o0_..State != ConnectionState.Closed)
				{
					this.oo0oOO0.Oo0o0_..Close();
				}
			}
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x001B4270 File Offset: 0x001B2470
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.0oO0__0O.();
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x001B4278 File Offset: 0x001B2478
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018B4 RID: 6324
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018B5 RID: 6325
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040018B6 RID: 6326
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018B7 RID: 6327
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;

		// Token: 0x040018B8 RID: 6328
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040018B9 RID: 6329
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040018BA RID: 6330
		private OO00OOO <<EMPTY_NAME>>;
	}
}
