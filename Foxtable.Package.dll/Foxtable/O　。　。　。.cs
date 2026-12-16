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
	// Token: 0x02000332 RID: 818
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x060030A7 RID: 12455 RVA: 0x0013A95C File Offset: 0x00138B5C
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

		// Token: 0x060030A8 RID: 12456 RVA: 0x0013A99C File Offset: 0x00138B9C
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

		// Token: 0x060030A9 RID: 12457 RVA: 0x0013ACDE File Offset: 0x00138EDE
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x0013ACE6 File Offset: 0x00138EE6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x0013ACEF File Offset: 0x00138EEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x0013ACF7 File Offset: 0x00138EF7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x0013AD00 File Offset: 0x00138F00
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._O_o.;
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x0013AD08 File Offset: 0x00138F08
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

		// Token: 0x060030AF RID: 12463 RVA: 0x0013AD4B File Offset: 0x00138F4B
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Label <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x0013AD53 File Offset: 0x00138F53
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Label A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x0013AD5C File Offset: 0x00138F5C
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x0013AD64 File Offset: 0x00138F64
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

		// Token: 0x060030B3 RID: 12467 RVA: 0x0013ADA7 File Offset: 0x00138FA7
		[CompilerGenerated]
		internal virtual SaveFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo._o.;
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x0013ADAF File Offset: 0x00138FAF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SaveFileDialog A_0)
		{
			this.Oo._o. = A_0;
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x0013ADB8 File Offset: 0x00138FB8
		public O\u3000\u3002\u3000\u3002\u3000\u3002()
		{
			base.Load += this.o.O0_O0OOO.;
			base.FormClosed += this.O.oooo0O_.;
			this.o_o_00o0._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x0013AE0C File Offset: 0x0013900C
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

		// Token: 0x060030B7 RID: 12471 RVA: 0x0013AE8C File Offset: 0x0013908C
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

		// Token: 0x060030B8 RID: 12472 RVA: 0x0013AF04 File Offset: 0x00139104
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

		// Token: 0x060030B9 RID: 12473 RVA: 0x0013B202 File Offset: 0x00139402
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400138B RID: 5003
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400138C RID: 5004
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400138D RID: 5005
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400138E RID: 5006
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400138F RID: 5007
		[CompilerGenerated]
		private System.Windows.Forms.Label <<EMPTY_NAME>>;

		// Token: 0x04001390 RID: 5008
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001391 RID: 5009
		[CompilerGenerated]
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x04001392 RID: 5010
		internal string <<EMPTY_NAME>>;
	}
}
