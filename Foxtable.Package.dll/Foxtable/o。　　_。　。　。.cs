using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000378 RID: 888
	[DesignerGenerated]
	internal partial class o\u3002\u3000\u3000_\u3002\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x0600383B RID: 14395 RVA: 0x0017FE3A File Offset: 0x0017E03A
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o__0O.o. != null)
			{
				this.o__0O.o..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x0017FE5C File Offset: 0x0017E05C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oo__O0_0.o0_o.(new Label());
			this.O_o.___o_O.(new Label());
			this.O._0O__.(new C1ComboBox());
			this.o0oO._0.(new C1ComboBox());
			this.O_o.___o_O.(new C1FlexGrid());
			this.o0oO._0.(new C1CheckBox());
			this.OOo.0_0.(new C1Button());
			this.o0oO._0.(new C1Button());
			this.OOo.0_0.(new C1CheckBox());
			this.O__OO0o.oo_0.(new Label());
			this.O__OO0o.oo_0.(new C1ComboBox());
			((ISupportInitialize)this.O._00oO_.()).BeginInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).BeginInit();
			((ISupportInitialize)this.O._00oO_.()).BeginInit();
			((ISupportInitialize)this.O._00oO_.()).BeginInit();
			((ISupportInitialize)this.O._00oO_.()).BeginInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).BeginInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).BeginInit();
			((ISupportInitialize)this.O.O_000.()).BeginInit();
			base.SuspendLayout();
			this.O._00oO_.().AutoSize = true;
			this.O._00oO_.().Location = new Point(10, 13);
			this.O._00oO_.().Name = "Label1";
			this.O._00oO_.().Size = new Size(77, 12);
			this.O._00oO_.().TabIndex = 0;
			this.O._00oO_.().Text = "父表/关联列:";
			this.OOo.0_0.().AutoSize = true;
			this.OOo.0_0.().Location = new Point(273, 13);
			this.OOo.0_0.().Name = "Label2";
			this.OOo.0_0.().Size = new Size(77, 12);
			this.OOo.0_0.().TabIndex = 1;
			this.OOo.0_0.().Tag = "子表";
			this.OOo.0_0.().Text = "子表/关联列:";
			this.O._00oO_.().AllowSpinLoop = false;
			this.O._00oO_.().Cursor = Cursors.Arrow;
			this.O._00oO_.().DropDownStyle = DropDownStyle.DropDownList;
			this.O._00oO_.().GapHeight = 0;
			this.O._00oO_.().ImagePadding = new Padding(0);
			this.O._00oO_.().ItemsDisplayMember = "";
			this.O._00oO_.().ItemsValueMember = "";
			this.O._00oO_.().Location = new Point(12, 28);
			this.O._00oO_.().Name = "cmbParentTable";
			this.O._00oO_.().Size = new Size(263, 19);
			this.O._00oO_.().TabIndex = 0;
			this.O._00oO_.().Tag = null;
			this.O0.o0o_OO_.().AllowSpinLoop = false;
			this.O0.o0o_OO_.().Cursor = Cursors.Arrow;
			this.O0.o0o_OO_.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0.o0o_OO_.().GapHeight = 0;
			this.O0.o0o_OO_.().ImagePadding = new Padding(0);
			this.O0.o0o_OO_.().ItemsDisplayMember = "";
			this.O0.o0o_OO_.().ItemsValueMember = "";
			this.O0.o0o_OO_.().Location = new Point(275, 28);
			this.O0.o0o_OO_.().Name = "cmbChildTable";
			this.O0.o0o_OO_.().Size = new Size(263, 19);
			this.O0.o0o_OO_.().TabIndex = 1;
			this.O0.o0o_OO_.().Tag = null;
			this.O._00oO_.().AutoClipboard = true;
			this.O._00oO_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
			this.O._00oO_.().ColumnInfo = "2,0,0,20,0,0,Columns:0{Width:261;}\t";
			this.O._00oO_.().ExtendLastCol = true;
			this.O._00oO_.().HighLight = HighLightEnum.WithFocus;
			this.O._00oO_.().Location = new Point(12, 55);
			this.O._00oO_.().Name = "grdCols";
			this.O._00oO_.().Rows.Count = 7;
			this.O._00oO_.().Rows.DefaultSize = 21;
			this.O._00oO_.().Rows.Fixed = 0;
			this.O._00oO_.().Size = new Size(526, 153);
			this.O._00oO_.().TabIndex = 2;
			this.O._00oO_.().AutoSize = true;
			this.O._00oO_.().BorderStyle = BorderStyle.None;
			this.O._00oO_.().Location = new Point(12, 221);
			this.O._00oO_.().Name = "CascateUpdate";
			this.O._00oO_.().Size = new Size(132, 16);
			this.O._00oO_.().TabIndex = 6;
			this.O._00oO_.().Text = "同步更新关联列内容";
			this.O._00oO_.().UseVisualStyleBackColor = true;
			this.O._00oO_.().Value = null;
			this.O._00oO_.().Location = new Point(197, 275);
			this.O._00oO_.().Name = "btnAccept";
			this.O._00oO_.().Size = new Size(75, 23);
			this.O._00oO_.().TabIndex = 3;
			this.O._00oO_.().Text = "确定";
			this.O._00oO_.().UseVisualStyleBackColor = true;
			this.O0.o0o_OO_.().DialogResult = DialogResult.Cancel;
			this.O0.o0o_OO_.().Location = new Point(278, 275);
			this.O0.o0o_OO_.().Name = "btnCancel";
			this.O0.o0o_OO_.().Size = new Size(75, 23);
			this.O0.o0o_OO_.().TabIndex = 4;
			this.O0.o0o_OO_.().Text = "取消";
			this.O0.o0o_OO_.().UseVisualStyleBackColor = true;
			this.O0.o0o_OO_.().AutoSize = true;
			this.O0.o0o_OO_.().BorderStyle = BorderStyle.None;
			this.O0.o0o_OO_.().Location = new Point(12, 243);
			this.O0.o0o_OO_.().Name = "CascateDelete";
			this.O0.o0o_OO_.().Size = new Size(108, 16);
			this.O0.o0o_OO_.().TabIndex = 7;
			this.O0.o0o_OO_.().Text = "同步删除关联行";
			this.O0.o0o_OO_.().UseVisualStyleBackColor = true;
			this.O0.o0o_OO_.().Value = null;
			this.O._0O__.().AutoSize = true;
			this.O._0O__.().Location = new Point(340, 223);
			this.O._0O__.().Name = "Label3";
			this.O._0O__.().Size = new Size(71, 12);
			this.O._0O__.().TabIndex = 8;
			this.O._0O__.().Text = "生成关联表:";
			this.O.O_000.().AllowSpinLoop = false;
			this.O.O_000.().Cursor = Cursors.Arrow;
			this.O.O_000.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.O_000.().GapHeight = 0;
			this.O.O_000.().ImagePadding = new Padding(0);
			this.O.O_000.().Items.Add("单向");
			this.O.O_000.().Items.Add("双向");
			this.O.O_000.().Items.Add("无");
			this.O.O_000.().ItemsDisplayMember = "";
			this.O.O_000.().ItemsValueMember = "";
			this.O.O_000.().Location = new Point(417, 220);
			this.O.O_000.().Name = "cmRelationTable";
			this.O.O_000.().Size = new Size(121, 19);
			this.O.O_000.().TabIndex = 9;
			this.O.O_000.().Tag = null;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(550, 307);
			base.Controls.Add(this.O.O_000.());
			base.Controls.Add(this.O._0O__.());
			base.Controls.Add(this.O0.o0o_OO_.());
			base.Controls.Add(this.O0.o0o_OO_.());
			base.Controls.Add(this.O._00oO_.());
			base.Controls.Add(this.O._00oO_.());
			base.Controls.Add(this.O._00oO_.());
			base.Controls.Add(this.O0.o0o_OO_.());
			base.Controls.Add(this.O._00oO_.());
			base.Controls.Add(this.OOo.0_0.());
			base.Controls.Add(this.O._00oO_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o.O0.OO.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "编辑关联";
			((ISupportInitialize)this.O._00oO_.()).EndInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).EndInit();
			((ISupportInitialize)this.O._00oO_.()).EndInit();
			((ISupportInitialize)this.O._00oO_.()).EndInit();
			((ISupportInitialize)this.O._00oO_.()).EndInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).EndInit();
			((ISupportInitialize)this.O0.o0o_OO_.()).EndInit();
			((ISupportInitialize)this.O.O_000.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x0018071B File Offset: 0x0017E91B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o__0O.o.;
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x00180723 File Offset: 0x0017E923
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o__0O.o. = A_0;
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x0018072C File Offset: 0x0017E92C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0_.o_O__OO0.;
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x00180734 File Offset: 0x0017E934
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0_.o_O__OO0. = A_0;
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x0018073D File Offset: 0x0017E93D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o__0O.o.;
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x00180748 File Offset: 0x0017E948
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.o.oO_.);
			C1ComboBox c1ComboBox = this.o__0O.o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged -= value;
			}
			this.o__0O.o. = A_0;
			c1ComboBox = this.o__0O.o.;
			if (c1ComboBox != null)
			{
				c1ComboBox.SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x0018078B File Offset: 0x0017E98B
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O__OO0o.oo_0.;
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x00180794 File Offset: 0x0017E994
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O_0o0o0.OO0.);
			C1ComboBox o__OO0o.oo_0. = this.O__OO0o.oo_0.;
			if (o__OO0o.oo_0. != null)
			{
				o__OO0o.oo_0..SelectedIndexChanged -= value;
			}
			this.O__OO0o.oo_0. = A_0;
			o__OO0o.oo_0. = this.O__OO0o.oo_0.;
			if (o__OO0o.oo_0. != null)
			{
				o__OO0o.oo_0..SelectedIndexChanged += value;
			}
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x001807D7 File Offset: 0x0017E9D7
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o__0O.o.;
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x001807DF File Offset: 0x0017E9DF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.o__0O.o. = A_0;
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x001807E8 File Offset: 0x0017E9E8
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_o.___o_O.;
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x001807F0 File Offset: 0x0017E9F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_o.___o_O. = A_0;
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x001807F9 File Offset: 0x0017E9F9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o.___o_O.;
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x00180804 File Offset: 0x0017EA04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO.oOO.);
			C1Button o_o.___o_O. = this.O_o.___o_O.;
			if (o_o.___o_O. != null)
			{
				o_o.___o_O..Click -= value;
			}
			this.O_o.___o_O. = A_0;
			o_o.___o_O. = this.O_o.___o_O.;
			if (o_o.___o_O. != null)
			{
				o_o.___o_O..Click += value;
			}
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x00180847 File Offset: 0x0017EA47
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__OO0o.oo_0.;
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x00180850 File Offset: 0x0017EA50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0oOO_oooO_O.);
			C1Button o__OO0o.oo_0. = this.O__OO0o.oo_0.;
			if (o__OO0o.oo_0. != null)
			{
				o__OO0o.oo_0..Click -= value;
			}
			this.O__OO0o.oo_0. = A_0;
			o__OO0o.oo_0. = this.O__OO0o.oo_0.;
			if (o__OO0o.oo_0. != null)
			{
				o__OO0o.oo_0..Click += value;
			}
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x00180893 File Offset: 0x0017EA93
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O__OO0o.oo_0.;
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x0018089B File Offset: 0x0017EA9B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O__OO0o.oo_0. = A_0;
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x001808A4 File Offset: 0x0017EAA4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO.o_0Oo_O0o_o.;
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x001808AC File Offset: 0x0017EAAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO.o_0Oo_O0o_o. = A_0;
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x001808B5 File Offset: 0x0017EAB5
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO.o_0Oo_O0o_o.;
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x001808BD File Offset: 0x0017EABD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OO.o_0Oo_O0o_o. = A_0;
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x001808C8 File Offset: 0x0017EAC8
		public o\u3002\u3000\u3000_\u3002\u3000\u3002\u3000\u3002(DataRow A_0)
		{
			base.Load += this.o0_._Oo0_OOO.;
			base.FormClosed += this.O.0oOO_oooO_O.;
			this.o0oO._0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o__0O.o. = A_0;
			if (A_0.RowState != DataRowState.Detached)
			{
				this.Text = this.Text + " - " + Conversions.ToString(A_0["Name"]);
				return;
			}
			this.Text += " - 新建";
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00180968 File Offset: 0x0017EB68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_1E:
					num2 = 3;
					if (!dataTable.frd_IsTemporary)
					{
						IL_29:
						num2 = 4;
						this.O._00oO_.().Items.Add(dataTable.Name);
						IL_43:
						num2 = 5;
						this.O0.o0o_OO_.().Items.Add(dataTable.Name);
					}
					IL_5D:
					num2 = 6;
				}
				IL_67:
				num2 = 7;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_72:
				num2 = 8;
				if (this.o__0O.o..IsNull("ParentTable"))
				{
					goto IL_A9;
				}
				IL_86:
				num2 = 9;
				this.O._00oO_.().SelectedItem = Conversions.ToString(this.o__0O.o.["ParentTable"]);
				IL_A9:
				num2 = 10;
				if (this.o__0O.o..IsNull("ChildTable"))
				{
					goto IL_E1;
				}
				IL_BE:
				num2 = 11;
				this.O0.o0o_OO_.().SelectedItem = Conversions.ToString(this.o__0O.o.["ChildTable"]);
				IL_E1:
				num2 = 12;
				if (this.o__0O.o..IsNull("ParentCols"))
				{
					goto IL_196;
				}
				IL_F9:
				num2 = 13;
				string[] array = Conversions.ToString(this.o__0O.o.["ParentCols"]).Split("\t".ToCharArray());
				IL_122:
				num2 = 14;
				string[] array2 = Conversions.ToString(this.o__0O.o.["ChildCols"]).Split("\t".ToCharArray());
				IL_14B:
				num2 = 15;
				int num3 = array.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_15B:
					num2 = 16;
					this.O._00oO_.()[i, 0] = array[i];
					IL_171:
					num2 = 17;
					this.O._00oO_.()[i, 1] = array2[i];
					IL_187:
					num2 = 18;
				}
				IL_196:
				num2 = 19;
				if (this.o__0O.o..IsNull("Property"))
				{
					goto IL_223;
				}
				IL_1AB:
				num2 = 20;
				fxDataRelationProperty fxDataRelationProperty = new fxDataRelationProperty();
				IL_1B5:
				num2 = 21;
				O__OO0__O.oO_OO0.OOoOO.(fxDataRelationProperty, Conversions.ToString(this.o__0O.o.["Property"]), '\v');
				IL_1D6:
				num2 = 22;
				if (!fxDataRelationProperty.CascadeUpdate)
				{
					goto IL_1F1;
				}
				IL_1E2:
				num2 = 23;
				this.O._00oO_.().Checked = true;
				IL_1F1:
				num2 = 24;
				if (!fxDataRelationProperty.CascadeDelete)
				{
					goto IL_20C;
				}
				IL_1FD:
				num2 = 25;
				this.O0.o0o_OO_.().Checked = true;
				IL_20C:
				num2 = 26;
				this.O.O_000.().SelectedIndex = (int)fxDataRelationProperty.RelationTable;
				goto IL_232;
				IL_223:
				num2 = 28;
				this.O.O_000.().SelectedIndex = 0;
				IL_232:
				goto IL_2F8;
				IL_237:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_2B9:
				goto IL_2ED;
				IL_2BB:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2CB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2BB;
			}
			IL_2ED:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2F8:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x00180C94 File Offset: 0x0017EE94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O._00oO_.().SelectedItem != null)
			{
				string a_ = Conversions.ToString(this.O._00oO_.().SelectedItem);
				this.O._00oO_.().Cols[0].ComboList = this.o0oO._0.(OO_00oOO.DataTables[a_]);
				if (OO_00oOO.DataTables[a_].BaseTable.PrimaryKey.Length > 0 && Operators.CompareString(OO_00oOO.DataTables[a_].BaseTable.PrimaryKey[0].ColumnName, "_Identify", true) == 0)
				{
					this.O._00oO_.().Cols[0].ComboList = this.o0oO._0.(OO_00oOO.DataTables[a_]) + "|_Identify";
				}
				else
				{
					this.O._00oO_.().Cols[0].ComboList = this.o0oO._0.(OO_00oOO.DataTables[a_]);
				}
				int num = this.O._00oO_.().Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(Conversions.ToString(this.O._00oO_.()[i, 0]), "", true) > 0 && !OO_00oOO.DataTables[Conversions.ToString(this.O._00oO_.().SelectedItem)].DataCols.Contains(Conversions.ToString(this.O._00oO_.()[i, 0])))
					{
						this.O._00oO_.()[i, 0] = "";
					}
				}
			}
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x00180E10 File Offset: 0x0017F010
		private string <<EMPTY_NAME>>(DataTable A_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (DataCol dataCol in A_0.DataCols)
				{
					if (!dataCol.IsTemporary)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("|");
						}
						stringBuilder.Append(dataCol.Name);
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
			return stringBuilder.ToString();
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00180E8C File Offset: 0x0017F08C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0.o0o_OO_.().SelectedItem != null)
			{
				this.O._00oO_.().Cols[1].ComboList = this.o0oO._0.(OO_00oOO.DataTables[Conversions.ToString(this.O0.o0o_OO_.().SelectedItem)]);
				int num = this.O._00oO_.().Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(Conversions.ToString(this.O._00oO_.()[i, 1]), "", true) > 0 && !OO_00oOO.DataTables[Conversions.ToString(this.O0.o0o_OO_.().SelectedItem)].DataCols.Contains(Conversions.ToString(this.O._00oO_.()[i, 1])))
					{
						this.O._00oO_.()[i, 1] = "";
					}
				}
			}
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x00180F68 File Offset: 0x0017F168
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num10;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!(this.O._00oO_.().SelectedItem == null | this.O0.o0o_OO_.().SelectedItem == null))
				{
					goto IL_42;
				}
				IL_28:
				num2 = 3;
				MessageBox.Show("没有选择关联表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_56C;
				IL_42:
				num2 = 5;
				DataTable dataTable = O00O0_oo_.o0._OO.().Tables[Conversions.ToString(this.O._00oO_.().SelectedItem)];
				IL_65:
				num2 = 6;
				DataTable dataTable2 = O00O0_oo_.o0._OO.().Tables[Conversions.ToString(this.O0.o0o_OO_.().SelectedItem)];
				IL_88:
				num2 = 7;
				StringBuilder stringBuilder = new StringBuilder();
				IL_91:
				num2 = 8;
				StringBuilder stringBuilder2 = new StringBuilder();
				IL_9A:
				num2 = 9;
				fxDataRelationProperty fxDataRelationProperty = new fxDataRelationProperty();
				IL_A4:
				num2 = 10;
				if (!OooOOoOOo.o0oo.0O00_o.(dataTable.TableName, dataTable2.TableName, this.o__0O.o.))
				{
					goto IL_DD;
				}
				IL_C2:
				num2 = 11;
				MessageBox.Show("指定的表之间已经存在关联，必须先删除之，才能重新定义关联！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_56C;
				IL_DD:
				num2 = 13;
				if (!this.O._00oO_.().Checked)
				{
					goto IL_F8;
				}
				IL_ED:
				num2 = 14;
				fxDataRelationProperty.CascadeUpdate = true;
				IL_F8:
				num2 = 15;
				if (!this.O0.o0o_OO_.().Checked)
				{
					goto IL_113;
				}
				IL_108:
				num2 = 16;
				fxDataRelationProperty.CascadeDelete = true;
				IL_113:
				num2 = 17;
				switch (this.O.O_000.().SelectedIndex)
				{
				case 0:
					IL_138:
					num2 = 19;
					fxDataRelationProperty.RelationTable = RelationPathEnum.One;
					break;
				case 1:
					IL_145:
					num2 = 21;
					fxDataRelationProperty.RelationTable = RelationPathEnum.Both;
					break;
				case 2:
					IL_152:
					num2 = 23;
					fxDataRelationProperty.RelationTable = RelationPathEnum.None;
					break;
				}
				IL_15D:
				num2 = 25;
				int num3 = this.O._00oO_.().Rows.Count - 1;
				int num4;
				for (int i = 0; i <= num3; i++)
				{
					IL_179:
					num2 = 26;
					if (Operators.CompareString(Conversions.ToString(this.O._00oO_.()[i, 0]), "", true) > 0 || Operators.CompareString(Conversions.ToString(this.O._00oO_.()[i, 1]), "", true) > 0)
					{
						IL_1BE:
						num2 = 27;
						num4 = i;
					}
					IL_1C4:
					num2 = 28;
				}
				IL_1D3:
				num2 = 29;
				int num5 = num4;
				for (int j = 0; j <= num5; j++)
				{
					IL_1DE:
					num2 = 30;
					if (Operators.CompareString(Conversions.ToString(this.O._00oO_.()[j, 0]), "", true) == 0 || Operators.CompareString(Conversions.ToString(this.O._00oO_.()[j, 1]), "", true) == 0)
					{
						IL_221:
						num2 = 31;
						MessageBox.Show("第" + Conversions.ToString(j) + "行没有选择关联列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						goto IL_56C;
					}
					IL_24D:
					num2 = 33;
				}
				IL_25C:
				num2 = 34;
				int num6 = num4;
				for (int k = 0; k <= num6; k++)
				{
					IL_26A:
					num2 = 35;
					if (dataTable.Columns[Conversions.ToString(this.O._00oO_.()[k, 0])].DataType != dataTable2.Columns[Conversions.ToString(this.O._00oO_.()[k, 1])].DataType)
					{
						IL_2B7:
						num2 = 36;
						MessageBox.Show("第" + Conversions.ToString(k) + "行关联列的类型不匹配！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						goto IL_56C;
					}
					IL_2E3:
					num2 = 38;
				}
				IL_2F5:
				num2 = 39;
				if (dataTable != dataTable2)
				{
					goto IL_35D;
				}
				IL_2FE:
				num2 = 40;
				IL_304:
				num2 = 41;
				int num7 = num4;
				for (int l = 0; l <= num7; l++)
				{
					IL_30F:
					num2 = 42;
					if (Operators.CompareString(Conversions.ToString(this.O._00oO_.()[l, 0]), Conversions.ToString(this.O._00oO_.()[l, 1]), true) != 0)
					{
						IL_340:
						num2 = 43;
						break;
					}
					IL_348:
					num2 = 45;
				}
				IL_357:
				num2 = 46;
				IL_35D:
				num2 = 47;
				if (!OooOOoOOo.O_.OOOo.(dataTable.TableName, dataTable2.TableName))
				{
					goto IL_390;
				}
				IL_375:
				num2 = 48;
				MessageBox.Show("表间关系存在死循环!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_56C;
				IL_390:
				num2 = 50;
				if (this.o__0O.o..RowState != DataRowState.Detached)
				{
					goto IL_43C;
				}
				IL_3A4:
				num2 = 51;
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("新建关联", "请输入关联名称:", "");
				IL_3BD:
				num2 = 52;
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(OooOOoOOo.OO_.O0.));
				IL_3D3:
				num2 = 53;
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() != DialogResult.OK)
				{
					goto IL_56C;
				}
				IL_3E3:
				num2 = 54;
				if (!OooOOoOOo.o._00.(o_u3000_u3000_u3000_u3002_u3000_u.Value, dataTable, dataTable2))
				{
					goto IL_56C;
				}
				IL_3FB:
				num2 = 56;
				this.o__0O.o.["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
				IL_415:
				num2 = 57;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows.Add(this.o__0O.o.);
				IL_43C:
				num2 = 60;
				int num8 = num4;
				for (int m = 0; m <= num8; m++)
				{
					IL_447:
					num2 = 61;
					if (stringBuilder.Length > 0)
					{
						IL_454:
						num2 = 62;
						stringBuilder.Append("\t");
						IL_464:
						num2 = 63;
						stringBuilder2.Append("\t");
					}
					IL_474:
					num2 = 64;
					stringBuilder.Append(Conversions.ToString(this.O._00oO_.()[m, 0]));
					IL_492:
					num2 = 65;
					stringBuilder2.Append(Conversions.ToString(this.O._00oO_.()[m, 1]));
					IL_4B0:
					num2 = 66;
				}
				IL_4BF:
				num2 = 67;
				this.o__0O.o.["ParentTable"] = dataTable.TableName;
				IL_4D9:
				num2 = 68;
				this.o__0O.o.["ChildTable"] = dataTable2.TableName;
				IL_4F3:
				num2 = 69;
				this.o__0O.o.["ParentCols"] = stringBuilder.ToString();
				IL_50D:
				num2 = 70;
				this.o__0O.o.["ChildCols"] = stringBuilder2.ToString();
				IL_527:
				num2 = 71;
				this.o__0O.o.["Property"] = O__OO0__O.O.__.(fxDataRelationProperty, false, '\v', false);
				IL_545:
				num2 = 72;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()], true);
				IL_562:
				num2 = 73;
				base.DialogResult = DialogResult.OK;
				IL_56C:
				goto IL_6E6;
				IL_571:
				int num9 = num10 + 1;
				num10 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num9);
				IL_6A7:
				goto IL_6DB;
				IL_6A9:
				num10 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_6B9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num10 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6A9;
			}
			IL_6DB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6E6:
			if (num10 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x00181680 File Offset: 0x0017F880
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o__0O.o..RowState != DataRowState.Detached)
			{
				this.o__0O.o..RejectChanges();
			}
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x001816A2 File Offset: 0x0017F8A2
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001737 RID: 5943
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001738 RID: 5944
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001739 RID: 5945
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400173A RID: 5946
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400173B RID: 5947
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x0400173C RID: 5948
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400173D RID: 5949
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400173E RID: 5950
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400173F RID: 5951
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001740 RID: 5952
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001741 RID: 5953
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001742 RID: 5954
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001743 RID: 5955
		private DataRow <<EMPTY_NAME>>;
	}
}
