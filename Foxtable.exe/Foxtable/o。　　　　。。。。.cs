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
	// Token: 0x02000347 RID: 839
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 : Form
	{
		// Token: 0x06003361 RID: 13153 RVA: 0x0015F04C File Offset: 0x0015D24C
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

		// Token: 0x06003362 RID: 13154 RVA: 0x0015F08C File Offset: 0x0015D28C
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

		// Token: 0x06003363 RID: 13155 RVA: 0x0015F52B File Offset: 0x0015D72B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x0015F533 File Offset: 0x0015D733
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x0015F53C File Offset: 0x0015D73C
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x0015F544 File Offset: 0x0015D744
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

		// Token: 0x06003367 RID: 13159 RVA: 0x0015F587 File Offset: 0x0015D787
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x0015F58F File Offset: 0x0015D78F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x0015F598 File Offset: 0x0015D798
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O000.o_o0_00__.;
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x0015F5A0 File Offset: 0x0015D7A0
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

		// Token: 0x0600336B RID: 13163 RVA: 0x0015F5E3 File Offset: 0x0015D7E3
		[CompilerGenerated]
		internal virtual OpenFileDialog <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x0015F5EB File Offset: 0x0015D7EB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(OpenFileDialog A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x0015F5F4 File Offset: 0x0015D7F4
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo0o.O.;
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x0015F5FC File Offset: 0x0015D7FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.Oo0o.O. = A_0;
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x0015F605 File Offset: 0x0015D805
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO._0oooO.;
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x0015F60D File Offset: 0x0015D80D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO._0oooO. = A_0;
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x0015F616 File Offset: 0x0015D816
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO.oO0__.;
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x0015F61E File Offset: 0x0015D81E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO.oO0__. = A_0;
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x0015F627 File Offset: 0x0015D827
		public o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002()
		{
			base.FormClosed += this.oOo.0ooo0o_O.;
			this.oo___oo00o0O._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x0015F65C File Offset: 0x0015D85C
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

		// Token: 0x06003375 RID: 13173 RVA: 0x0015F748 File Offset: 0x0015D948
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

		// Token: 0x06003376 RID: 13174 RVA: 0x0015F7F8 File Offset: 0x0015D9F8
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

		// Token: 0x06003377 RID: 13175 RVA: 0x0015F8A0 File Offset: 0x0015DAA0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001498 RID: 5272
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001499 RID: 5273
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400149A RID: 5274
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400149B RID: 5275
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400149C RID: 5276
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400149D RID: 5277
		[CompilerGenerated]
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x0400149E RID: 5278
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400149F RID: 5279
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040014A0 RID: 5280
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040014A1 RID: 5281
		internal string <<EMPTY_NAME>>;

		// Token: 0x040014A2 RID: 5282
		internal DataSet <<EMPTY_NAME>>;
	}
}
