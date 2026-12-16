using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000341 RID: 833
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x060032C6 RID: 12998 RVA: 0x00159F54 File Offset: 0x00158154
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO.0O_O. != null)
				{
					this.oO.0O_O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x00159F94 File Offset: 0x00158194
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.Oo._o.(new C1CheckBox());
			this.o_o_00o0._.(new C1Button());
			this.OOo.____.(new C1Button());
			this.Oo._o.(new System.Windows.Forms.Label());
			this.Oo._o.(new CheckedListBox());
			this.Oo._o.(new SaveFileDialog());
			base.SuspendLayout();
			this.o_o_00o0._.().AutoSize = true;
			this.o_o_00o0._.().Location = new Point(15, 326);
			this.o_o_00o0._.().Name = "OnlySelected";
			this.o_o_00o0._.().Size = new Size(72, 16);
			this.o_o_00o0._.().TabIndex = 1;
			this.o_o_00o0._.().Text = "仅选定行";
			this.o_o_00o0._.().UseVisualStyleBackColor = true;
			this.OOo.____.().DialogResult = DialogResult.Cancel;
			this.OOo.____.().Location = new Point(259, 368);
			this.OOo.____.().Name = "Button3";
			this.OOo.____.().Size = new Size(75, 23);
			this.OOo.____.().TabIndex = 3;
			this.OOo.____.().Text = "取消";
			this.OOo.____.().UseVisualStyleBackColor = true;
			this.o_o_00o0._.().DialogResult = DialogResult.OK;
			this.o_o_00o0._.().Location = new Point(168, 368);
			this.o_o_00o0._.().Name = "Button2";
			this.o_o_00o0._.().Size = new Size(75, 23);
			this.o_o_00o0._.().TabIndex = 2;
			this.o_o_00o0._.().Text = "确定";
			this.o_o_00o0._.().UseVisualStyleBackColor = true;
			this.o_o_00o0._.().AutoSize = true;
			this.o_o_00o0._.().Location = new Point(15, 14);
			this.o_o_00o0._.().Name = "Label1";
			this.o_o_00o0._.().Size = new Size(47, 12);
			this.o_o_00o0._.().TabIndex = 44;
			this.o_o_00o0._.().Text = "选择列:";
			this.o_o_00o0._.().FormattingEnabled = true;
			this.o_o_00o0._.().Location = new Point(15, 34);
			this.o_o_00o0._.().Name = "lstColumns";
			this.o_o_00o0._.().Size = new Size(471, 276);
			this.o_o_00o0._.().TabIndex = 0;
			this.o_o_00o0._.().Filter = "XML文件(*.xml)|*.xml";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(500, 407);
			base.Controls.Add(this.o_o_00o0._.());
			base.Controls.Add(this.OOo.____.());
			base.Controls.Add(this.o_o_00o0._.());
			base.Controls.Add(this.o_o_00o0._.());
			base.Controls.Add(this.o_o_00o0._.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.......";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "导出";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x0015A2D6 File Offset: 0x001584D6
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x0015A2DE File Offset: 0x001584DE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x0015A2E7 File Offset: 0x001584E7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x0015A2EF File Offset: 0x001584EF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x0015A2F8 File Offset: 0x001584F8
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._O_o.;
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x0015A300 File Offset: 0x00158500
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.oooo0O_.);
			C1Button oo._O_o. = this.Oo._O_o.;
			if (oo._O_o. != null)
			{
				oo._O_o..Click -= value;
			}
			this.Oo._O_o. = A_0;
			oo._O_o. = this.Oo._O_o.;
			if (oo._O_o. != null)
			{
				oo._O_o..Click += value;
			}
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x0015A343 File Offset: 0x00158543
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Label <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x0015A34B File Offset: 0x0015854B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Label A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x0015A354 File Offset: 0x00158554
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x0015A35C File Offset: 0x0015855C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.o_o_00o0._.);
			CheckedListBox oo._o. = this.Oo._o.;
			if (oo._o. != null)
			{
				oo._o..ItemCheck -= value;
			}
			this.Oo._o. = A_0;
			oo._o. = this.Oo._o.;
			if (oo._o. != null)
			{
				oo._o..ItemCheck += value;
			}
		}

		// Token: 0x060032D2 RID: 13010 RVA: 0x0015A39F File Offset: 0x0015859F
		[CompilerGenerated]
		internal virtual SaveFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x0015A3A7 File Offset: 0x001585A7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SaveFileDialog A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x0015A3B0 File Offset: 0x001585B0
		public O\u3000\u3002\u3000\u3002\u3000\u3002()
		{
			base.Load += this.o.O0_O0OOO.;
			base.FormClosed += this.O.oooo0O_.;
			this.o_o_00o0._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x0015A404 File Offset: 0x00158604
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Table table = OO_00oOO.CurrentTable;
			this.o_o_00o0._.().Items.Add("全选", true);
			int @fixed = table.foxGrid.Cols.Fixed;
			int num = table.foxGrid.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				this.o_o_00o0._.().Items.Add(table.foxGrid.Cols[i].Name, true);
			}
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x0015A484 File Offset: 0x00158684
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			if (this.o_o_00o0._.().GetItemRectangle(A_1.Index).Contains(this.o_o_00o0._.().PointToClient(Control.MousePosition)) && A_1.Index == 0)
			{
				bool value = A_1.NewValue == CheckState.Checked;
				int num = this.o_o_00o0._.().Items.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.o_o_00o0._.().SetItemChecked(i, value);
				}
			}
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x0015A4FC File Offset: 0x001586FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = OO_00oOO.CurrentTable.DataTable.BaseTable;
			this.Cursor = Cursors.WaitCursor;
			Foxtable.RibbonMenu.StatusBar.Message1 = "正在导出...";
			Application.DoEvents();
			int num = this.o_o_00o0._.().Items.Count - 1;
			for (int i = 1; i <= num; i++)
			{
				if (this.o_o_00o0._.().GetItemChecked(i))
				{
					list.Add(this.o_o_00o0._.().Items[i].ToString());
				}
			}
			stringBuilder.AppendLine("<?xml version=\"1.0\" standalone=\"yes\"?>");
			stringBuilder.AppendLine("<DocumentElement>");
			int num2 = OO_00oOO.CurrentTable.foxGrid.Rows.Fixed;
			int num3 = OO_00oOO.CurrentTable.foxGrid.Rows.Count - 1;
			if (this.o_o_00o0._.().Checked)
			{
				num2 = OO_00oOO.CurrentTable.foxGrid.Selection.TopRow;
				num3 = OO_00oOO.CurrentTable.foxGrid.Selection.BottomRow;
			}
			int num4 = num2;
			int num5 = num3;
			for (int j = num4; j <= num5; j++)
			{
				if (OO_00oOO.CurrentTable.foxGrid.Rows[j].DataIndex >= 0)
				{
					DataRowView dataRowView = OO_00oOO.CurrentTable.View.O_.o_oOo_O.(OO_00oOO.CurrentTable.foxGrid.Rows[j].DataIndex);
					stringBuilder.AppendLine("  <" + dataTable.TableName + ">");
					int num6 = list.Count - 1;
					for (int k = 0; k <= num6; k++)
					{
						if (!dataRowView.Row.IsNull(list[k]))
						{
							string text = "";
							if (OO_00oOO.CurrentTable.Cols.Contains(list[k]))
							{
								text = OO_00oOO.CurrentTable.foxGrid.Cols[list[k]].Format;
							}
							stringBuilder.Append("    <" + list[k] + ">");
							if (Operators.CompareString(text, "", true) > 0)
							{
								stringBuilder.Append(Strings.Format(RuntimeHelpers.GetObjectValue(dataRowView[list[k]]), text));
							}
							else
							{
								stringBuilder.Append(dataRowView[list[k]].ToString());
							}
							stringBuilder.AppendLine("</" + list[k] + ">");
						}
					}
					stringBuilder.AppendLine("  </" + dataTable.TableName + ">");
				}
			}
			stringBuilder.Append("</DocumentElement>");
			c.oo0o__o00O._.().FileSystem.WriteAllText(this.oO.0O_O., stringBuilder.ToString(), false);
			this.Cursor = Cursors.Default;
			Foxtable.RibbonMenu.StatusBar.Message1 = "";
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x0015A7FA File Offset: 0x001589FA
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400145B RID: 5211
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400145C RID: 5212
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400145D RID: 5213
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400145E RID: 5214
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400145F RID: 5215
		[CompilerGenerated]
		private System.Windows.Forms.Label <<EMPTY_NAME>>;

		// Token: 0x04001460 RID: 5216
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001461 RID: 5217
		[CompilerGenerated]
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001462 RID: 5218
		internal string <<EMPTY_NAME>>;
	}
}
