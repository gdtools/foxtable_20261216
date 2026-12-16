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
	// Token: 0x02000338 RID: 824
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 : Form
	{
		// Token: 0x06003142 RID: 12610 RVA: 0x0013FA54 File Offset: 0x0013DC54
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.Oo0o.O. != null)
				{
					this.Oo0o.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x0013FA94 File Offset: 0x0013DC94
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_o.00o.(new C1FlexGrid());
			this.o_o.00o.(new C1ComboBox());
			this.o_o.00o.(new C1Button());
			this.O000.o_o0_00__.(new C1Button());
			this.o_o.00o.(new OpenFileDialog());
			this.O000.o_o0_00__.(new RadioButton());
			this.o_o.00o.(new RadioButton());
			this.o_.oO_OO0_O.(new RadioButton());
			((ISupportInitialize)this.oo___oo00o0O._.()).BeginInit();
			base.SuspendLayout();
			this.oo___oo00o0O._.().AllowEditing = false;
			this.oo___oo00o0O._.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.oo___oo00o0O._.().Location = new Point(12, 48);
			this.oo___oo00o0O._.().Name = "Grid";
			this.oo___oo00o0O._.().Rows.Count = 1;
			this.oo___oo00o0O._.().Rows.DefaultSize = 20;
			this.oo___oo00o0O._.().SelectionMode = SelectionModeEnum.Column;
			this.oo___oo00o0O._.().Size = new Size(646, 345);
			this.oo___oo00o0O._.().TabIndex = 1;
			this.oo___oo00o0O._.().DropDownStyle = DropDownStyle.DropDownList;
			this.oo___oo00o0O._.().Location = new Point(12, 12);
			this.oo___oo00o0O._.().Name = "lstTables";
			this.oo___oo00o0O._.().Size = new Size(374, 20);
			this.oo___oo00o0O._.().TabIndex = 0;
			this.oo.oO_o0_o00O.().DialogResult = DialogResult.Cancel;
			this.oo.oO_o0_o00O.().Location = new Point(333, 442);
			this.oo.oO_o0_o00O.().Name = "Button3";
			this.oo.oO_o0_o00O.().Size = new Size(75, 23);
			this.oo.oO_o0_o00O.().TabIndex = 6;
			this.oo.oO_o0_o00O.().Text = "取消";
			this.oo.oO_o0_o00O.().UseVisualStyleBackColor = true;
			this.oo___oo00o0O._.().Location = new Point(252, 442);
			this.oo___oo00o0O._.().Name = "Button2";
			this.oo___oo00o0O._.().Size = new Size(75, 23);
			this.oo___oo00o0O._.().TabIndex = 5;
			this.oo___oo00o0O._.().Text = "确定";
			this.oo___oo00o0O._.().UseVisualStyleBackColor = true;
			this.oo___oo00o0O._.().Filter = "XML文件(*.xml)|*.xml";
			this.oo.oO_o0_o00O.().AutoSize = true;
			this.oo.oO_o0_o00O.().Location = new Point(272, 408);
			this.oo.oO_o0_o00O.().Name = "IgnorePrimaryKey";
			this.oo.oO_o0_o00O.().Size = new Size(203, 16);
			this.oo.oO_o0_o00O.().TabIndex = 4;
			this.oo.oO_o0_o00O.().Text = "合并过程不比较主键(无条件合并)";
			this.oo.oO_o0_o00O.().UseVisualStyleBackColor = true;
			this.OOo.0__O.().AutoSize = true;
			this.OOo.0__O.().Checked = true;
			this.OOo.0__O.().Location = new Point(142, 408);
			this.OOo.0__O.().Name = "SkipExistRow";
			this.OOo.0__O.().Size = new Size(107, 16);
			this.OOo.0__O.().TabIndex = 3;
			this.OOo.0__O.().TabStop = true;
			this.OOo.0__O.().Text = "跳过同主键记录";
			this.OOo.0__O.().UseVisualStyleBackColor = true;
			this.oo___oo00o0O._.().AutoSize = true;
			this.oo___oo00o0O._.().Location = new Point(12, 408);
			this.oo___oo00o0O._.().Name = "UpdateExistRow";
			this.oo___oo00o0O._.().Size = new Size(107, 16);
			this.oo___oo00o0O._.().TabIndex = 2;
			this.oo___oo00o0O._.().Text = "更新同主键记录";
			this.oo___oo00o0O._.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(673, 477);
			base.Controls.Add(this.oo.oO_o0_o00O.());
			base.Controls.Add(this.OOo.0__O.());
			base.Controls.Add(this.oo___oo00o0O._.());
			base.Controls.Add(this.oo___oo00o0O._.());
			base.Controls.Add(this.oo___oo00o0O._.());
			base.Controls.Add(this.oo.oO_o0_o00O.());
			base.Controls.Add(this.oo___oo00o0O._.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o....O0.";
			base.ShowIcon = false;
			this.Text = "合并";
			((ISupportInitialize)this.oo___oo00o0O._.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x0013FF33 File Offset: 0x0013E133
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x0013FF3B File Offset: 0x0013E13B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x0013FF44 File Offset: 0x0013E144
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x0013FF4C File Offset: 0x0013E14C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O000.o_o0_00__.);
			C1ComboBox oo0o.O. = this.Oo0o.O.;
			if (oo0o.O. != null)
			{
				oo0o.O..SelectedIndexChanged -= value;
			}
			this.Oo0o.O. = A_0;
			oo0o.O. = this.Oo0o.O.;
			if (oo0o.O. != null)
			{
				oo0o.O..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x0013FF8F File Offset: 0x0013E18F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x0013FF97 File Offset: 0x0013E197
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x0013FFA0 File Offset: 0x0013E1A0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O000.o_o0_00__.;
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x0013FFA8 File Offset: 0x0013E1A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOo.0ooo0o_O.);
			C1Button o000.o_o0_00__. = this.O000.o_o0_00__.;
			if (o000.o_o0_00__. != null)
			{
				o000.o_o0_00__..Click -= value;
			}
			this.O000.o_o0_00__. = A_0;
			o000.o_o0_00__. = this.O000.o_o0_00__.;
			if (o000.o_o0_00__. != null)
			{
				o000.o_o0_00__..Click += value;
			}
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x0013FFEB File Offset: 0x0013E1EB
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x0013FFF3 File Offset: 0x0013E1F3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x0013FFFC File Offset: 0x0013E1FC
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x00140004 File Offset: 0x0013E204
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x0014000D File Offset: 0x0013E20D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO._0oooO.;
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x00140015 File Offset: 0x0013E215
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO._0oooO. = A_0;
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x0014001E File Offset: 0x0013E21E
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO.oO0__.;
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x00140026 File Offset: 0x0013E226
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO.oO0__. = A_0;
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x0014002F File Offset: 0x0013E22F
		public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002()
		{
			base.FormClosed += this.oOo.0ooo0o_O.;
			this.oo___oo00o0O._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x00140064 File Offset: 0x0013E264
		internal bool <<EMPTY_NAME>>()
		{
			this.Oo0o.O. = new DataSet();
			this.Oo0o.O..ReadXml(this.Oo0o.O.);
			bool result;
			if (this.Oo0o.O..Tables.Count > 0)
			{
				this.oo___oo00o0O._.().Items.Add("请选择要合并的表...");
				try
				{
					foreach (object obj in this.Oo0o.O..Tables)
					{
						DataTable dataTable = (DataTable)obj;
						this.oo___oo00o0O._.().Items.Add(dataTable.TableName);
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
				if (this.oo___oo00o0O._.().Items.Count == 2)
				{
					this.oo___oo00o0O._.().SelectedIndex = 1;
				}
				else
				{
					this.oo___oo00o0O._.().SelectedIndex = 0;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x00140150 File Offset: 0x0013E350
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo___oo00o0O._.().AutoResize = true;
			if (this.oo___oo00o0O._.().SelectedIndex == 0)
			{
				this.oo___oo00o0O._.().DataSource = null;
				return;
			}
			this.oo___oo00o0O._.().DataSource = this.Oo0o.O..Tables[this.oo___oo00o0O._.().SelectedItem.ToString()];
			for (int i = this.oo___oo00o0O._.().Cols.Count - 1; i >= 1; i += -1)
			{
				if (O__OO0__O.oO0.o0O..Contains(this.oo___oo00o0O._.().Cols[i].Name))
				{
					this.oo___oo00o0O._.().Cols.Remove(i);
				}
			}
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x00140200 File Offset: 0x0013E400
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo___oo00o0O._.().SelectedIndex >= 1)
			{
				try
				{
					TableMergeTypeEnum a_;
					if (this.oo___oo00o0O._.().Checked)
					{
						a_ = TableMergeTypeEnum.UpdateExistRow;
					}
					else if (this.oo.oO_o0_o00O.().Checked)
					{
						a_ = TableMergeTypeEnum.IgnorePrimaryKey;
					}
					else
					{
						a_ = TableMergeTypeEnum.UpdateExistRow;
					}
					this.Cursor = Cursors.WaitCursor;
					if (OooOOoOOo.o__o0__O_0O.0_.(this.oo___oo00o0O._.(), this.oo___oo00o0O._.().SelectedItem.ToString(), a_))
					{
						base.DialogResult = DialogResult.OK;
					}
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "");
					this.Cursor = Cursors.Default;
				}
			}
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x001402A8 File Offset: 0x0013E4A8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040013C8 RID: 5064
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040013C9 RID: 5065
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040013CA RID: 5066
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040013CB RID: 5067
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013CC RID: 5068
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013CD RID: 5069
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x040013CE RID: 5070
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013CF RID: 5071
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013D0 RID: 5072
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040013D1 RID: 5073
		internal string <<EMPTY_NAME>>;

		// Token: 0x040013D2 RID: 5074
		internal DataSet <<EMPTY_NAME>>;
	}
}
