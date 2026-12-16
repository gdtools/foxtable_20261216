using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000275 RID: 629
	[DesignerGenerated]
	internal partial class oO0 : DropDownForm
	{
		// Token: 0x06001E88 RID: 7816 RVA: 0x000D17A4 File Offset: 0x000CF9A4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0ooo.0. != null)
				{
					this.o0ooo.0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000D17E4 File Offset: 0x000CF9E4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0ooo.0.(new System.Windows.Forms.TreeView());
			base.SuspendLayout();
			this.o0ooo.0.().Dock = DockStyle.Fill;
			this.o0ooo.0.().Location = new Point(0, 0);
			this.o0ooo.0.().Name = "TreeView1";
			this.o0ooo.0.().Size = new Size(244, 327);
			this.o0ooo.0.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.None;
			base.ClientSize = new Size(244, 327);
			base.Controls.Add(this.o0ooo.0.());
			base.Name = "frmDropTree";
			this.Text = "DropTree";
			base.ResumeLayout(false);
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000D18BC File Offset: 0x000CFABC
		[CompilerGenerated]
		internal virtual System.Windows.Forms.TreeView <<EMPTY_NAME>>()
		{
			return this.o0ooo.0.;
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000D18C4 File Offset: 0x000CFAC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.TreeView A_0)
		{
			TreeViewEventHandler value = new TreeViewEventHandler(this.o0ooo.0.);
			System.Windows.Forms.TreeView treeView = this.o0ooo.0.;
			if (treeView != null)
			{
				treeView.AfterSelect -= value;
			}
			this.o0ooo.0. = A_0;
			treeView = this.o0ooo.0.;
			if (treeView != null)
			{
				treeView.AfterSelect += value;
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000D1908 File Offset: 0x000CFB08
		internal oO0(string A_0, string A_1, bool A_2 = true)
		{
			base.PostChanges += this.o0ooo.0.;
			this.o0ooo.0. = '\\';
			this.o_OoOo0.0_o. = '|';
			this.o0ooo.0.();
			this.oOOo.oo0O. = A_1.Split(new char[]
			{
				'|'
			});
			Foxtable.WinForm.TreeView treeView = new Foxtable.WinForm.TreeView(this.o0ooo.0.());
			if (A_2)
			{
				treeView.Load(A_0);
				return;
			}
			treeView.LoadFromString(A_0);
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000D1978 File Offset: 0x000CFB78
		internal oO0(DataTable A_0, string A_1, string A_2, string A_3, char A_4, string A_5, string A_6)
		{
			base.PostChanges += this.o0ooo.0.;
			this.o0ooo.0. = '\\';
			this.o_OoOo0.0_o. = '|';
			this.o0ooo.0.();
			this.oOOo.oo0O. = A_0;
			this.oOOo.oo0O. = A_1;
			this.oo0.0. = A_2;
			this.oOOo.oo0O. = A_3.Split(new char[]
			{
				'|'
			});
			this.o0ooo.0. = A_4;
			this.o0oOo_o.0O. = A_5;
			this.o._oO_. = A_6;
			this.ooo.0OOo00.();
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000D1A00 File Offset: 0x000CFC00
		internal void <<EMPTY_NAME>>()
		{
			if (this.oOOo.oo0O. != null)
			{
				if (this.oOOo.oo0O..StartsWith("{") && this.oOOo.oo0O..EndsWith("}"))
				{
					new Foxtable.WinForm.TreeView(this.o0ooo.0.()).CreateDataTree(this.oOOo.oo0O..BaseTable, this.oOOo.oo0O..Trim(new char[]
					{
						'{',
						'}'
					}), Conversions.ToString(this.o0ooo.0.), this.o0oOo_o.0O., this.o._oO_., "", this.oo0.0.);
					return;
				}
				O_0_OoOoO.o0O0Oo_O.oOO0.(this.o0ooo.0.(), this.oOOo.oo0O..BaseTable, this.o0oOo_o.0O., this.o._oO_., this.oo0.0., this.oOOo.oo0O., true);
			}
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x000D1AC4 File Offset: 0x000CFCC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOOo.oo0O. != null && base.DialogResult == DialogResult.OK && this.o0ooo.0.().SelectedNode != null)
			{
				string a_ = "ValidateEdit";
				Table table = this.oOOo.oo0O..Table;
				List<string> list = new List<string>();
				string[] array;
				if (Operators.CompareString(this.oo0.0., "", true) > 0)
				{
					System.Windows.Forms.TreeNode selectedNode = this.o0ooo.0.().SelectedNode;
					if (selectedNode.Tag == null)
					{
						return;
					}
					array = selectedNode.Tag.ToString().Split(new char[]
					{
						'\t'
					});
				}
				else
				{
					array = this.o0ooo.0.().SelectedNode.FullPath.Split(new char[]
					{
						'\\'
					});
				}
				if (this.oOOo.oo0O.)
				{
					foreach (string text in array)
					{
						if (text.IndexOf(this.o_OoOo0.0_o.) >= 0)
						{
							list.AddRange(text.Split(new char[]
							{
								this.o_OoOo0.0_o.
							}));
						}
						else
						{
							list.Add(text);
						}
					}
				}
				else
				{
					list.AddRange(array);
				}
				int num = this.oOOo.oo0O..Length;
				int num2 = num - 1;
				for (int j = 0; j <= num2; j++)
				{
					string text2 = this.oOOo.oo0O.[j];
					if (Operators.CompareString(text2, "", true) != 0 && this.oOOo.oo0O..Table.DataTable.DataCols.Contains(text2))
					{
						string a_2;
						if (list.Count > j)
						{
							a_2 = list[j];
						}
						else
						{
							a_2 = "";
						}
						ValidateEditEventArgs validateEditEventArgs = new ValidateEditEventArgs(table, this.oOOo.oo0O., table.Cols[text2], a_2, null);
						O00O0_oo_.OOoo0_00.O0o_O.(table.DataTable.O.O00_O., a_, new object[]
						{
							validateEditEventArgs
						}, false, table.DataTable.Name, false);
						if (!validateEditEventArgs.Cancel && table.foxGrid.FindForm() != null && table.DataTable.GlobalHandler.ValidateEdit)
						{
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
							{
								validateEditEventArgs
							}, false, "全局表事件", false);
						}
						if (validateEditEventArgs.Cancel)
						{
							return;
						}
						((C1FlexGrid)base.OwnerControl.Parent).FinishEditing(true);
					}
				}
				int num3 = num - 1;
				for (int k = 0; k <= num3; k++)
				{
					string text3 = this.oOOo.oo0O.[k];
					if (Operators.CompareString(text3, "", true) != 0 && this.oOOo.oo0O..Table.DataTable.DataCols.Contains(text3))
					{
						try
						{
							if (list.Count > k)
							{
								this.oOOo.oo0O.[text3] = list[k];
							}
							else
							{
								this.oOOo.oo0O.[text3] = null;
							}
						}
						catch (Exception a_3)
						{
							O0_0_O__.o0OOo__._o.(a_3, "");
						}
						RowColEventArgs rowColEventArgs = new RowColEventArgs(table, this.oOOo.oo0O., table.Cols[text3], null);
						MethodInfo o_OoO0o.oo. = table.DataTable.O_OoO0o.oo.;
						if (o_OoO0o.oo. != null)
						{
							try
							{
								o_OoO0o.oo..Invoke(null, new object[]
								{
									rowColEventArgs
								});
							}
							catch (Exception a_4)
							{
								O0_0_O__.o0OOo__._o.(a_4, "表，" + table.DataTable.Name + "，AfterEdit");
							}
						}
					}
				}
			}
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x000D1E4C File Offset: 0x000D004C
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (this.o0ooo.0.().SelectedNode != null && this.oo0.0.)
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x04000CD4 RID: 3284
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000CD5 RID: 3285
		[CompilerGenerated]
		private System.Windows.Forms.TreeView <<EMPTY_NAME>>;

		// Token: 0x04000CD6 RID: 3286
		internal string[] <<EMPTY_NAME>>;

		// Token: 0x04000CD7 RID: 3287
		internal char <<EMPTY_NAME>>;

		// Token: 0x04000CD8 RID: 3288
		internal char <<EMPTY_NAME>>;

		// Token: 0x04000CD9 RID: 3289
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000CDA RID: 3290
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x04000CDB RID: 3291
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000CDC RID: 3292
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000CDD RID: 3293
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000CDE RID: 3294
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000CDF RID: 3295
		internal Row <<EMPTY_NAME>>;

		// Token: 0x04000CE0 RID: 3296
		internal bool <<EMPTY_NAME>>;
	}
}
