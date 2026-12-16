using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.XLS;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000462 RID: 1122
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3002\u3002 : Form
	{
		// Token: 0x06004B92 RID: 19346 RVA: 0x00223234 File Offset: 0x00221434
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0_O0o._OOO. != null)
				{
					this.o0_O0o._OOO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x00223274 File Offset: 0x00221474
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO._oO_.(new C1Button());
			this.O.____oO_O00.(new C1Button());
			this.oooo0.00__0O.(new PropertyGrid());
			this.o_OoOo__0._O.(new C1Button());
			this.O0_.o_O_00O0.(new C1Button());
			this.o_O0.OO_.(new C1Button());
			this.oooo0.00__0O.(new ListBox());
			this.oooo0.00__0O.(new C1Button());
			((ISupportInitialize)this.O0O.o0O0OO_.()).BeginInit();
			((ISupportInitialize)this.o__0.o_OoOo0Oo.()).BeginInit();
			((ISupportInitialize)this.O0.0OO0_.()).BeginInit();
			((ISupportInitialize)this.O_.0_oOO0_Oo0_.()).BeginInit();
			((ISupportInitialize)this.O0_.o_O_00O0.()).BeginInit();
			((ISupportInitialize)this.oO._oO_.()).BeginInit();
			base.SuspendLayout();
			this.O0O.o0O0OO_.().Location = new Point(402, 251);
			this.O0O.o0O0OO_.().Name = "btnCancel";
			this.O0O.o0O0OO_.().Size = new Size(75, 23);
			this.O0O.o0O0OO_.().TabIndex = 7;
			this.O0O.o0O0OO_.().Text = "取消";
			this.O0O.o0O0OO_.().UseVisualStyleBackColor = true;
			this.o__0.o_OoOo0Oo.().Location = new Point(324, 251);
			this.o__0.o_OoOo0Oo.().Name = "btnOk";
			this.o__0.o_OoOo0Oo.().Size = new Size(75, 23);
			this.o__0.o_OoOo0Oo.().TabIndex = 6;
			this.o__0.o_OoOo0Oo.().Text = "确定";
			this.o__0.o_OoOo0Oo.().UseVisualStyleBackColor = true;
			this.o.OOOo_0.().Location = new Point(202, 12);
			this.o.OOOo_0.().Name = "PropertyGrid1";
			this.o.OOOo_0.().Size = new Size(275, 223);
			this.o.OOOo_0.().TabIndex = 1;
			this.o.OOOo_0.().ToolbarVisible = false;
			this.O0.0OO0_.().Location = new Point(90, 251);
			this.O0.0OO0_.().Name = "btnDelete";
			this.O0.0OO0_.().Size = new Size(75, 23);
			this.O0.0OO0_.().TabIndex = 3;
			this.O0.0OO0_.().Text = "删除";
			this.O0.0OO0_.().UseVisualStyleBackColor = true;
			this.O_.0_oOO0_Oo0_.().Location = new Point(12, 251);
			this.O_.0_oOO0_Oo0_.().Name = "btnAdd";
			this.O_.0_oOO0_Oo0_.().Size = new Size(75, 23);
			this.O_.0_oOO0_Oo0_.().TabIndex = 2;
			this.O_.0_oOO0_Oo0_.().Text = "增加";
			this.O_.0_oOO0_Oo0_.().UseVisualStyleBackColor = true;
			this.O0_.o_O_00O0.().Location = new Point(168, 251);
			this.O0_.o_O_00O0.().Name = "btnPreview";
			this.O0_.o_O_00O0.().Size = new Size(75, 23);
			this.O0_.o_O_00O0.().TabIndex = 4;
			this.O0_.o_O_00O0.().Text = "预览";
			this.O0_.o_O_00O0.().UseVisualStyleBackColor = true;
			this.o.OOOo_0.().FormattingEnabled = true;
			this.o.OOOo_0.().IntegralHeight = false;
			this.o.OOOo_0.().ItemHeight = 12;
			this.o.OOOo_0.().Location = new Point(12, 12);
			this.o.OOOo_0.().Name = "ListBox1";
			this.o.OOOo_0.().Size = new Size(184, 223);
			this.o.OOOo_0.().TabIndex = 0;
			this.oO._oO_.().Location = new Point(246, 251);
			this.oO._oO_.().Name = "btnRename";
			this.oO._oO_.().Size = new Size(75, 23);
			this.oO._oO_.().TabIndex = 5;
			this.oO._oO_.().Text = "重命名";
			this.oO._oO_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(492, 283);
			base.Controls.Add(this.oO._oO_.());
			base.Controls.Add(this.o.OOOo_0.());
			base.Controls.Add(this.O0_.o_O_00O0.());
			base.Controls.Add(this.O0O.o0O0OO_.());
			base.Controls.Add(this.o__0.o_OoOo0Oo.());
			base.Controls.Add(this.o.OOOo_0.());
			base.Controls.Add(this.O0.0OO0_.());
			base.Controls.Add(this.O_.0_oOO0_Oo0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.OoO0O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "Excel报表";
			((ISupportInitialize)this.O0O.o0O0OO_.()).EndInit();
			((ISupportInitialize)this.o__0.o_OoOo0Oo.()).EndInit();
			((ISupportInitialize)this.O0.0OO0_.()).EndInit();
			((ISupportInitialize)this.O_.0_oOO0_Oo0_.()).EndInit();
			((ISupportInitialize)this.O0_.o_O_00O0.()).EndInit();
			((ISupportInitialize)this.oO._oO_.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x00223789 File Offset: 0x00221989
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oooo0.00__0O.;
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x00223794 File Offset: 0x00221994
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO.O0.);
			C1Button c1Button = this.oooo0.00__0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oooo0.00__0O. = A_0;
			c1Button = this.oooo0.00__0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x002237D7 File Offset: 0x002219D7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooOO00.O000O.;
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x002237E0 File Offset: 0x002219E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__.O.);
			C1Button c1Button = this.ooOO00.O000O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooOO00.O000O. = A_0;
			c1Button = this.ooOO00.O000O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x00223823 File Offset: 0x00221A23
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x0022382C File Offset: 0x00221A2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.o.OOOo_0.);
			PropertyGrid propertyGrid = this.o0_O0o._OOO.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o0_O0o._OOO. = A_0;
			propertyGrid = this.o0_O0o._OOO.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06004B9A RID: 19354 RVA: 0x0022386F File Offset: 0x00221A6F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o_0o.;
		}

		// Token: 0x06004B9B RID: 19355 RVA: 0x00223878 File Offset: 0x00221A78
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0OO_0_o.);
			C1Button c1Button = this.o.o_0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o_0o. = A_0;
			c1Button = this.o.o_0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B9C RID: 19356 RVA: 0x002238BB File Offset: 0x00221ABB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_O.0OOoOoO.;
		}

		// Token: 0x06004B9D RID: 19357 RVA: 0x002238C4 File Offset: 0x00221AC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooOOO_.O.);
			C1Button o0_O.0OOoOoO. = this.O0_O.0OOoOoO.;
			if (o0_O.0OOoOoO. != null)
			{
				o0_O.0OOoOoO..Click -= value;
			}
			this.O0_O.0OOoOoO. = A_0;
			o0_O.0OOoOoO. = this.O0_O.0OOoOoO.;
			if (o0_O.0OOoOoO. != null)
			{
				o0_O.0OOoOoO..Click += value;
			}
		}

		// Token: 0x06004B9E RID: 19358 RVA: 0x00223907 File Offset: 0x00221B07
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_O_.00_0_.;
		}

		// Token: 0x06004B9F RID: 19359 RVA: 0x00223910 File Offset: 0x00221B10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0.0OO0_.);
			C1Button c1Button = this.oO_O_.00_0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_O_.00_0_. = A_0;
			c1Button = this.oO_O_.00_0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x00223953 File Offset: 0x00221B53
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x06004BA1 RID: 19361 RVA: 0x0022395B File Offset: 0x00221B5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o0_O0o._OOO. = A_0;
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x00223964 File Offset: 0x00221B64
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o0_o__0.o0O0.;
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x0022396C File Offset: 0x00221B6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0O0ooOO_._o0.);
			C1Button o_o0_o__0.o0O0. = this.O_o0_o__0.o0O0.;
			if (o_o0_o__0.o0O0. != null)
			{
				o_o0_o__0.o0O0..Click -= value;
			}
			this.O_o0_o__0.o0O0. = A_0;
			o_o0_o__0.o0O0. = this.O_o0_o__0.o0O0.;
			if (o_o0_o__0.o0O0. != null)
			{
				o_o0_o__0.o0O0..Click += value;
			}
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x002239AF File Offset: 0x00221BAF
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.o0_O0o._OOO.;
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x002239B8 File Offset: 0x00221BB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.O_.0_oOO0_Oo0_.);
			CurrencyManager currencyManager = this.o0_O0o._OOO.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged -= value;
			}
			this.o0_O0o._OOO. = A_0;
			currencyManager = this.o0_O0o._OOO.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged += value;
			}
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x002239FC File Offset: 0x00221BFC
		public O\u3000\u3002\u3002\u3000\u3002\u3002()
		{
			base.FormClosed += this.O0.0OO0_.;
			base.Load += this.O0__O0.0OO.;
			this.o0_O0o._OOO. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.o.OOOo_0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x00223A68 File Offset: 0x00221C68
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o0_O0o._OOO., true);
			XLSFunctions.Reports.OoO._0_O.();
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x00223A90 File Offset: 0x00221C90
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O0o._OOO. = new DataView(this.o0_O0o._OOO., "[Table] = '" + OO_00oOO.MainTable.DataTable.Name + "' And [Type] = " + Conversions.ToString(5), "", DataViewRowState.CurrentRows);
			this.o.OOOo_0.().DisplayMember = "Name";
			this.o.OOOo_0.().DataSource = this.o0_O0o._OOO.;
			this.oooo0.00__0O.((CurrencyManager)this.BindingContext[this.o0_O0o._OOO.]);
			this.O_.0_oOO0_Oo0_.(this.o.OOOo_0.(), null);
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x00223B23 File Offset: 0x00221D23
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o0_O0o._OOO., true);
			XLSFunctions.Reports.OoO._0_O.();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x00223B42 File Offset: 0x00221D42
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0_O0o._OOO..RejectChanges();
			XLSFunctions.Reports.OoO._0_O.();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x00223B60 File Offset: 0x00221D60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position >= 0 && MessageBox.Show("确定要删除选定的报表吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				((DataRowView)this.o.OOOo_0.().Current).Delete();
				XLSFunctions.Reports.OoO._0_O.();
			}
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x00223BB0 File Offset: 0x00221DB0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = this.o0_O0o._OOO..NewRow();
			dataRow["Table"] = OO_00oOO.MainTable.Name;
			dataRow["Type"] = ExtendTablePropertyTypeEnum.ExcelReport;
			dataRow["Name"] = O__OO0__O.o_o__0._Oo.(this.o0_O0o._OOO., this.o0_O0o._OOO..Columns["Name"], "报表");
			this.o0_O0o._OOO..Rows.Add(dataRow);
			this.o.OOOo_0.().Position = this.o.OOOo_0.().Count - 1;
			XLSFunctions.Reports.OoO._0_O.();
		}

		// Token: 0x06004BAD RID: 19373 RVA: 0x00223C54 File Offset: 0x00221E54
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position >= 0)
			{
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "请输入报表名称:", Conversions.ToString(((DataRowView)this.o.OOOo_0.().Current)["Name"]));
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.oooo0.00__0O.));
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					((DataRowView)this.o.OOOo_0.().Current)["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					((DataRowView)this.o.OOOo_0.().Current).EndEdit();
				}
			}
			XLSFunctions.Reports.OoO._0_O.();
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00223CF8 File Offset: 0x00221EF8
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入报表名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
			{
				foreach (DataRow dataRow in this.o0_O0o._OOO..Select("", "", DataViewRowState.CurrentRows))
				{
					if (Operators.CompareString(Conversions.ToString(dataRow["Name"]), A_1.Value, true) == 0 && Conversions.ToInteger(dataRow["Type"]) == 5)
					{
						MessageBox.Show("已经存在同名报表，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						A_1.Cancel = true;
					}
				}
			}
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x00223DBC File Offset: 0x00221FBC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o.OOOo_0.().Position < 0)
			{
				this.o.OOOo_0.().SelectedObject = null;
				return;
			}
			DataRowView dataRowView = (DataRowView)this.o.OOOo_0.().Current;
			ReportProperty reportProperty = new ReportProperty();
			if (!dataRowView.Row.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(reportProperty, Conversions.ToString(dataRowView["Property"]), '\v');
			}
			this.o.OOOo_0.().SelectedObject = reportProperty;
		}

		// Token: 0x06004BB0 RID: 19376 RVA: 0x00223E31 File Offset: 0x00222031
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			((DataRowView)this.o.OOOo_0.().Current).Row["Property"] = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.o.OOOo_0.().SelectedObject), false, '\v', false);
		}

		// Token: 0x06004BB1 RID: 19377 RVA: 0x00223E6C File Offset: 0x0022206C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			XLSFunctions.Reports.OoO._0_O.();
			if (this.o.OOOo_0.().Position >= 0)
			{
				DataRowView dataRowView = (DataRowView)this.o.OOOo_0.().Current;
				XLSFunctions.Reports[Conversions.ToString(dataRowView["Name"])].Build();
			}
		}

		// Token: 0x04001EB3 RID: 7859
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001EB4 RID: 7860
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EB5 RID: 7861
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EB6 RID: 7862
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001EB7 RID: 7863
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EB8 RID: 7864
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EB9 RID: 7865
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EBA RID: 7866
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001EBB RID: 7867
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001EBC RID: 7868
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04001EBD RID: 7869
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04001EBE RID: 7870
		private DataTable <<EMPTY_NAME>>;
	}
}
