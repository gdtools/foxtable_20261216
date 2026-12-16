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
	// Token: 0x02000383 RID: 899
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000 : Form
	{
		// Token: 0x06003999 RID: 14745 RVA: 0x0018E4AE File Offset: 0x0018C6AE
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.oo0oOO0.Oo0o0_. != null)
			{
				this.oo0oOO0.Oo0o0_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x0018E4D0 File Offset: 0x0018C6D0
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

		// Token: 0x0600399B RID: 14747 RVA: 0x0018E82C File Offset: 0x0018CA2C
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x0018E834 File Offset: 0x0018CA34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x0600399D RID: 14749 RVA: 0x0018E83D File Offset: 0x0018CA3D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x0600399E RID: 14750 RVA: 0x0018E848 File Offset: 0x0018CA48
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

		// Token: 0x0600399F RID: 14751 RVA: 0x0018E88B File Offset: 0x0018CA8B
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x0018E893 File Offset: 0x0018CA93
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x0018E89C File Offset: 0x0018CA9C
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.oo.0oO0__0O.;
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0018E8A4 File Offset: 0x0018CAA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.oo.0oO0__0O. = A_0;
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0018E8B0 File Offset: 0x0018CAB0
		public O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(OleDbConnection A_0, string A_1, OO00OOO A_2 = null)
		{
			base.FormClosed += this.O.__oOo.;
			this.O__OO.Oo_O_0_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo0oOO0.Oo0o0_. = A_0;
			this.oo0oOO0.Oo0o0_. = A_2;
			this.O.__oOo.().Text = A_1;
			this.oo.0oO0__0O.();
		}

		// Token: 0x060039A4 RID: 14756 RVA: 0x0018E910 File Offset: 0x0018CB10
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

		// Token: 0x060039A5 RID: 14757 RVA: 0x0018EB3C File Offset: 0x0018CD3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo.0oO0__0O.();
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0018EB44 File Offset: 0x0018CD44
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017DB RID: 6107
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017DC RID: 6108
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040017DD RID: 6109
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017DE RID: 6110
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;

		// Token: 0x040017DF RID: 6111
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040017E0 RID: 6112
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040017E1 RID: 6113
		private OO00OOO <<EMPTY_NAME>>;
	}
}
