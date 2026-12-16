using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200037C RID: 892
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O : Form
	{
		// Token: 0x06003963 RID: 14691 RVA: 0x0019A388 File Offset: 0x00198588
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.ooo__. != null)
				{
					this.o_.ooo__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x0019A3C8 File Offset: 0x001985C8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0o0o00__000._.(new ListBox());
			this.O0o0o00__000._.(new PropertyGrid());
			this.O0o0o00__000._.(new C1Button());
			this.o._oO_O__0O.(new C1Button());
			this.O0o0o00__000._.(new RichTextBox());
			this.O00O00O.o.(new C1Button());
			this.o_OO.0_.(new C1Button());
			this.O0_o0.OOO.(new C1Button());
			base.SuspendLayout();
			this.o0_.oO__0_o0.().FormattingEnabled = true;
			this.o0_.oO__0_o0.().ItemHeight = 12;
			this.o0_.oO__0_o0.().Location = new Point(12, 12);
			this.o0_.oO__0_o0.().Name = "ListBox1";
			this.o0_.oO__0_o0.().Size = new Size(201, 364);
			this.o0_.oO__0_o0.().TabIndex = 0;
			this.o0_.oO__0_o0.().Location = new Point(230, 12);
			this.o0_.oO__0_o0.().Name = "PropertyGrid1";
			this.o0_.oO__0_o0.().Size = new Size(384, 202);
			this.o0_.oO__0_o0.().TabIndex = 1;
			this.o0_.oO__0_o0.().ToolbarVisible = false;
			this.OO0.oOO___.().Location = new Point(455, 390);
			this.OO0.oOO___.().Name = "btnOK";
			this.OO0.oOO___.().Size = new Size(75, 23);
			this.OO0.oOO___.().TabIndex = 2;
			this.OO0.oOO___.().Text = "确定";
			this.OO0.oOO___.().UseVisualStyleBackColor = true;
			this.O0.0O0O_OO.().Location = new Point(536, 390);
			this.O0.0O0O_OO.().Name = "btnCancel";
			this.O0.0O0O_OO.().Size = new Size(75, 23);
			this.O0.0O0O_OO.().TabIndex = 3;
			this.O0.0O0O_OO.().Text = "取消";
			this.O0.0O0O_OO.().UseVisualStyleBackColor = true;
			this.o0_.oO__0_o0.().Location = new Point(230, 220);
			this.o0_.oO__0_o0.().Name = "RichTextBox1";
			this.o0_.oO__0_o0.().ReadOnly = true;
			this.o0_.oO__0_o0.().Size = new Size(384, 156);
			this.o0_.oO__0_o0.().TabIndex = 4;
			this.o0_.oO__0_o0.().Text = "";
			this.OOoo_O._o.().Location = new Point(12, 390);
			this.OOoo_O._o.().Name = "btnAdd";
			this.OOoo_O._o.().Size = new Size(75, 23);
			this.OOoo_O._o.().TabIndex = 5;
			this.OOoo_O._o.().Text = "增加";
			this.OOoo_O._o.().UseVisualStyleBackColor = true;
			this.O0o.O0.().Location = new Point(93, 390);
			this.O0o.O0.().Name = "btnDel";
			this.O0o.O0.().Size = new Size(75, 23);
			this.O0o.O0.().TabIndex = 6;
			this.O0o.O0.().Text = "删除";
			this.O0o.O0.().UseVisualStyleBackColor = true;
			this.O00O00O.o.().Location = new Point(174, 390);
			this.O00O00O.o.().Name = "Button1";
			this.O00O00O.o.().Size = new Size(75, 23);
			this.O00O00O.o.().TabIndex = 7;
			this.O00O00O.o.().Text = "输出代码";
			this.O00O00O.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(626, 421);
			base.Controls.Add(this.O00O00O.o.());
			base.Controls.Add(this.O0o.O0.());
			base.Controls.Add(this.OOoo_O._o.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.Controls.Add(this.O0.0O0O_OO.());
			base.Controls.Add(this.OO0.oOO___.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.Controls.Add(this.o0_.oO__0_o0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.o.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "计划管理";
			base.ResumeLayout(false);
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x0019A853 File Offset: 0x00198A53
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x0019A85B File Offset: 0x00198A5B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x0019A864 File Offset: 0x00198A64
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x0019A86C File Offset: 0x00198A6C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.o0_.oO__0_o0.);
			PropertyGrid propertyGrid = this.o_.ooo__.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o_.ooo__. = A_0;
			propertyGrid = this.o_.ooo__.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x0019A8AF File Offset: 0x00198AAF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o0o00__000._.;
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x0019A8B8 File Offset: 0x00198AB8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0o.O0.);
			C1Button o0o0o00__000._. = this.O0o0o00__000._.;
			if (o0o0o00__000._. != null)
			{
				o0o0o00__000._..Click -= value;
			}
			this.O0o0o00__000._. = A_0;
			o0o0o00__000._. = this.O0o0o00__000._.;
			if (o0o0o00__000._. != null)
			{
				o0o0o00__000._..Click += value;
			}
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x0019A8FB File Offset: 0x00198AFB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o000O.;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x0019A904 File Offset: 0x00198B04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0.ooO.);
			C1Button c1Button = this.o.o000O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o000O. = A_0;
			c1Button = this.o.o000O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x0019A947 File Offset: 0x00198B47
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x0019A94F File Offset: 0x00198B4F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o_.ooo__. = A_0;
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x0019A958 File Offset: 0x00198B58
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.O00oOO_o0o0.;
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x0019A960 File Offset: 0x00198B60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0.oOOO000.);
			C1Button c1Button = this.o.O00oOO_o0o0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.O00oOO_o0o0. = A_0;
			c1Button = this.o.O00oOO_o0o0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x0019A9A3 File Offset: 0x00198BA3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_o0.OOO.;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x0019A9AC File Offset: 0x00198BAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.OOOO_OOO.);
			C1Button o0_o0.OOO. = this.O0_o0.OOO.;
			if (o0_o0.OOO. != null)
			{
				o0_o0.OOO..Click -= value;
			}
			this.O0_o0.OOO. = A_0;
			o0_o0.OOO. = this.O0_o0.OOO.;
			if (o0_o0.OOO. != null)
			{
				o0_o0.OOO..Click += value;
			}
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x0019A9EF File Offset: 0x00198BEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O_oOoOOOo._O.;
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x0019A9F8 File Offset: 0x00198BF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO0.oOO___.);
			C1Button c1Button = this.o0O_oOoOOOo._O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0O_oOoOOOo._O. = A_0;
			c1Button = this.o0O_oOoOOOo._O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x0019AA3B File Offset: 0x00198C3B
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.o_.ooo__.;
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x0019AA44 File Offset: 0x00198C44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.O0.0O0O_OO.);
			CurrencyManager currencyManager = this.o_.ooo__.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged -= value;
			}
			this.o_.ooo__. = A_0;
			currencyManager = this.o_.ooo__.;
			if (currencyManager != null)
			{
				currencyManager.CurrentChanged += value;
			}
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x0019AA88 File Offset: 0x00198C88
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_.ooo__. = new DataView(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], "[Type] = " + Conversions.ToString(3), "", DataViewRowState.CurrentRows);
			this.o0_.oO__0_o0.().DisplayMember = "Name";
			this.o0_.oO__0_o0.().DataSource = this.o_.ooo__.;
			this.O0o0o00__000._.((CurrencyManager)this.BindingContext[this.o_.ooo__.]);
			this.O0.0O0O_OO.(this.o0_.oO__0_o0.(), null);
			this.o_.ooo__. = false;
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x0019AB1C File Offset: 0x00198D1C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = this.o_.ooo__..Table.NewRow();
			string value = O__OO0__O.o_o__0._Oo.(this.o_.ooo__..Table, this.o_.ooo__..Table.Columns["Name"], "计划");
			dataRow["Name"] = value;
			dataRow["Type"] = oooOo.oO00oo._0_.;
			dataRow["Config"] = "";
			this.o_.ooo__..Table.Rows.Add(dataRow);
			this.o0_.oO__0_o0.().Position = this.o0_.oO__0_o0.().Count - 1;
			this.o_.ooo__. = true;
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x0019ABCC File Offset: 0x00198DCC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0_.oO__0_o0.().Position > -1)
			{
				((DataRowView)this.o0_.oO__0_o0.().Current).Delete();
				this.o_.ooo__. = true;
			}
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x0019ABF8 File Offset: 0x00198DF8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o0_.oO__0_o0.().SelectedObject = null;
				IL_15:
				num2 = 3;
				if (this.o0_.oO__0_o0.().Position <= -1)
				{
					goto IL_F6;
				}
				IL_28:
				num2 = 4;
				DataRow row = ((DataRowView)this.o0_.oO__0_o0.().Current).Row;
				IL_40:
				num2 = 5;
				TimerProperty timerProperty = new TimerProperty();
				IL_49:
				num2 = 6;
				if (row.IsNull("Config"))
				{
					goto IL_82;
				}
				IL_58:
				num2 = 7;
				O__OO0__O.oO_OO0.OOoOO.(timerProperty, o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(row["Config"]), "Timer", O00O0_oo_.O.oO__o.()), '\v');
				IL_82:
				num2 = 8;
				timerProperty.Name = row["Name"].ToString();
				IL_9B:
				num2 = 9;
				this.o0_.oO__0_o0.().SelectedObject = timerProperty;
				IL_AB:
				num2 = 10;
				if (timerProperty.Tick == null || timerProperty.Tick.Count <= 0)
				{
					goto IL_E3;
				}
				IL_C6:
				num2 = 11;
				this.o0_.oO__0_o0.().Text = timerProperty.Tick[0];
				goto IL_F6;
				IL_E3:
				num2 = 13;
				this.o0_.oO__0_o0.().Text = "";
				IL_F6:
				goto IL_180;
				IL_FB:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_141:
				goto IL_175;
				IL_143:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_153:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_143;
			}
			IL_175:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_180:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0019ADAC File Offset: 0x00198FAC
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataRow row = ((DataRowView)this.o0_.oO__0_o0.().Current).Row;
				IL_1F:
				num2 = 3;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Name", true) != 0)
				{
					goto IL_19C;
				}
				IL_41:
				num2 = 4;
				if (Operators.CompareString(A_1.OldValue.ToString(), A_1.ChangedItem.Value.ToString(), true) == 0)
				{
					goto IL_17C;
				}
				IL_69:
				num2 = 5;
				DataColumn[] a_ = new DataColumn[]
				{
					this.o_.ooo__..Table.Columns["Name"],
					this.o_.ooo__..Table.Columns["Type"]
				};
				IL_AD:
				num2 = 6;
				string[] a_2 = new string[]
				{
					A_1.ChangedItem.Value.ToString(),
					row["Type"].ToString()
				};
				IL_DD:
				num2 = 7;
				if (!O__OO0__O.o_o__0._Oo.(this.o_.ooo__..Table, a_, a_2))
				{
					goto IL_132;
				}
				IL_F5:
				num2 = 8;
				MessageBox.Show("相同名称的计划已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				IL_10A:
				num2 = 9;
				((TimerProperty)this.o0_.oO__0_o0.().SelectedObject).Name = A_1.OldValue.ToString();
				goto IL_289;
				IL_132:
				num2 = 11;
				if (O__OO0__O.O.__.(A_1.ChangedItem.Value.ToString(), "计划名称", 32, false))
				{
					goto IL_17C;
				}
				IL_154:
				num2 = 12;
				((TimerProperty)this.o0_.oO__0_o0.().SelectedObject).Name = A_1.OldValue.ToString();
				goto IL_289;
				IL_17C:
				num2 = 14;
				row["Name"] = RuntimeHelpers.GetObjectValue(A_1.ChangedItem.Value);
				goto IL_1FC;
				IL_19C:
				num2 = 16;
				string a_3 = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.o0_.oO__0_o0.().SelectedObject), false, '\v', false) + "\v" + O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.o0_.oO__0_o0.().SelectedObject), true, '\v', false);
				IL_1DD:
				num2 = 17;
				row["Config"] = o__Oo__OOO0_.o__0__.o0o0O_.(a_3, "Timer", O00O0_oo_.O.oO__o.());
				IL_1FC:
				num2 = 18;
				if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Tick", true) != 0)
				{
					goto IL_27F;
				}
				IL_21C:
				num2 = 19;
				TimerProperty timerProperty = (TimerProperty)this.o0_.oO__0_o0.().SelectedObject;
				IL_231:
				num2 = 20;
				if (timerProperty.Tick == null || timerProperty.Tick.Count <= 0)
				{
					goto IL_269;
				}
				IL_24C:
				num2 = 21;
				this.o0_.oO__0_o0.().Text = timerProperty.Tick[0];
				goto IL_27C;
				IL_269:
				num2 = 23;
				this.o0_.oO__0_o0.().Text = "";
				IL_27C:
				timerProperty = null;
				IL_27F:
				num2 = 25;
				this.o_.ooo__. = true;
				IL_289:
				goto IL_343;
				IL_28E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_304:
				goto IL_338;
				IL_306:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_316:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_306;
			}
			IL_338:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_343:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0019B120 File Offset: 0x00199320
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Project.dll";
			if (this.o_.ooo__.)
			{
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				O00O0_oo_.O___.O_0OoO. = Ooo_.O._00o.(O00O0_oo_.O__o00o0.Ooo., O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], O00O0_oo_.O.oO__o.(), text, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]);
				O00O0_oo_.O__o00o0.Ooo..Oo.0oOoO.();
				OO_00oOO.FileSys.FileExists(text);
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, true);
			}
			else
			{
				if (OO_00oOO.FileSys.FileExists(text))
				{
					O00O0_oo_.O___.O_0OoO. = Assembly.Load(File.ReadAllBytes(text));
					O00O0_oo_.O__o00o0.Ooo..Oo.0oOoO.();
				}
				OO_00oOO.MyTimers.Clear();
				foreach (DataRow dataRow in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select("[Type] = " + Conversions.ToString(3)))
				{
					TimerProperty timerProperty = new TimerProperty();
					Timer timer = new Timer();
					if (!dataRow.IsNull("Config"))
					{
						O__OO0__O.oO_OO0.OOoOO.(timerProperty, o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow["Config"]), "Timer", O00O0_oo_.O.oO__o.()), '\v');
					}
					timer.Name = Conversions.ToString(dataRow["Name"]);
					string a_ = "Timer_" + timer.Name;
					timer.Tag = a_;
					timer.Interval = timerProperty.Interval;
					timer.Enabled = timerProperty.Enabled;
					timer.CanPause = timerProperty.CanPause;
					OO_00oOO.MyTimers.Add(Conversions.ToString(dataRow["Name"]), timer);
				}
			}
			base.Close();
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0019B307 File Offset: 0x00199507
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.o_.ooo__. || MessageBox.Show("确定要取消修改吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
			{
				this.o_.ooo__..Table.RejectChanges();
				base.Close();
			}
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0019B33C File Offset: 0x0019953C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OO_00oOO.o__.OO0o.(OO_00oOO.OOO0O__OOO.OO._0__O., "");
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0019B34C File Offset: 0x0019954C
		public o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O()
		{
			base.Load += this.o.OO00OO.;
			base.FormClosed += this.OO0.oOO___.;
			this.o0_.oO__0_o0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				"ProjectCode",
				oooOo.oO_.O000o_o.
			});
			if (dataRow != null)
			{
				string text = Conversions.ToString(dataRow["Config"]);
				text = O00O0_oo_.OOoo0_00.O0o_O.(text, null);
				O__OO0__O.oO_OO0.OOoOO.(O00O0_oo_.O__o00o0.Ooo., text, '\v');
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x0019B3FD File Offset: 0x001995FD
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400177E RID: 6014
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400177F RID: 6015
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001780 RID: 6016
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x04001781 RID: 6017
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001782 RID: 6018
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001783 RID: 6019
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x04001784 RID: 6020
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001785 RID: 6021
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001786 RID: 6022
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001787 RID: 6023
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04001788 RID: 6024
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x04001789 RID: 6025
		internal bool <<EMPTY_NAME>>;
	}
}
