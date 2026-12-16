using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003C8 RID: 968
	internal class O_0Oo_00o : C1DropDownControl, O_OoO
	{
		// Token: 0x06003DC1 RID: 15809 RVA: 0x001ADB79 File Offset: 0x001ABD79
		[CompilerGenerated]
		private virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x001ADB84 File Offset: 0x001ABD84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.ooOO00_0.0_O_.);
			EventHandler value2 = new EventHandler(this.ooOO00_0.0_O_.);
			ListControlConvertEventHandler value3 = new ListControlConvertEventHandler(this.ooOO00_0.0_O_.);
			CustomCheckedListBox o0.OOOo0o. = this.O0.OOOo0o.;
			if (o0.OOOo0o. != null)
			{
				o0.OOOo0o..ItemCheck -= value;
				o0.OOOo0o..SelectedIndexChanged -= value2;
				o0.OOOo0o..Format -= value3;
			}
			this.O0.OOOo0o. = A_0;
			o0.OOOo0o. = this.O0.OOOo0o.;
			if (o0.OOOo0o. != null)
			{
				o0.OOOo0o..ItemCheck += value;
				o0.OOOo0o..SelectedIndexChanged += value2;
				o0.OOOo0o..Format += value3;
			}
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x001ADC00 File Offset: 0x001ABE00
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.oo_oO___0__Oo A_0)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo2;
			do
			{
				oo_oO___0__Oo2 = oo_oO___0__Oo;
				O_0Oo_00o.oo_oO___0__Oo value = (O_0Oo_00o.oo_oO___0__Oo)Delegate.Combine(oo_oO___0__Oo2, A_0);
				oo_oO___0__Oo = Interlocked.CompareExchange<O_0Oo_00o.oo_oO___0__Oo>(ref this.o._O0o0., value, oo_oO___0__Oo2);
			}
			while (oo_oO___0__Oo != oo_oO___0__Oo2);
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x001ADC38 File Offset: 0x001ABE38
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.oo_oO___0__Oo A_0)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo2;
			do
			{
				oo_oO___0__Oo2 = oo_oO___0__Oo;
				O_0Oo_00o.oo_oO___0__Oo value = (O_0Oo_00o.oo_oO___0__Oo)Delegate.Remove(oo_oO___0__Oo2, A_0);
				oo_oO___0__Oo = Interlocked.CompareExchange<O_0Oo_00o.oo_oO___0__Oo>(ref this.o._O0o0., value, oo_oO___0__Oo2);
			}
			while (oo_oO___0__Oo != oo_oO___0__Oo2);
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x001ADC70 File Offset: 0x001ABE70
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.OOoO A_0)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			O_0Oo_00o.OOoO oooO2;
			do
			{
				oooO2 = oooO;
				O_0Oo_00o.OOoO value = (O_0Oo_00o.OOoO)Delegate.Combine(oooO2, A_0);
				oooO = Interlocked.CompareExchange<O_0Oo_00o.OOoO>(ref this.o._O0o0., value, oooO2);
			}
			while (oooO != oooO2);
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x001ADCA8 File Offset: 0x001ABEA8
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.OOoO A_0)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			O_0Oo_00o.OOoO oooO2;
			do
			{
				oooO2 = oooO;
				O_0Oo_00o.OOoO value = (O_0Oo_00o.OOoO)Delegate.Remove(oooO2, A_0);
				oooO = Interlocked.CompareExchange<O_0Oo_00o.OOoO>(ref this.o._O0o0., value, oooO2);
			}
			while (oooO != oooO2);
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x001ADCE0 File Offset: 0x001ABEE0
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.O_0_O0_oO A_0)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO2;
			do
			{
				o_0_O0_oO2 = o_0_O0_oO;
				O_0Oo_00o.O_0_O0_oO value = (O_0Oo_00o.O_0_O0_oO)Delegate.Combine(o_0_O0_oO2, A_0);
				o_0_O0_oO = Interlocked.CompareExchange<O_0Oo_00o.O_0_O0_oO>(ref this.o._O0o0., value, o_0_O0_oO2);
			}
			while (o_0_O0_oO != o_0_O0_oO2);
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x001ADD18 File Offset: 0x001ABF18
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_0Oo_00o.O_0_O0_oO A_0)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO2;
			do
			{
				o_0_O0_oO2 = o_0_O0_oO;
				O_0Oo_00o.O_0_O0_oO value = (O_0Oo_00o.O_0_O0_oO)Delegate.Remove(o_0_O0_oO2, A_0);
				o_0_O0_oO = Interlocked.CompareExchange<O_0Oo_00o.O_0_O0_oO>(ref this.o._O0o0., value, o_0_O0_oO2);
			}
			while (o_0_O0_oO != o_0_O0_oO2);
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x001ADD50 File Offset: 0x001ABF50
		internal O_0Oo_00o()
		{
			base.DropDownOpened += this.O0o._.;
			base.Enter += this.o0.__o0ooo.;
			base.FontChanged += this.O0O0oO._oo_.;
			base.GotFocus += this.oo0_0.o__.;
			base.KeyDown += this.o0oo._.;
			base.KeyPress += this.o0oo._.;
			this.O0.OOOo0o. = BooleanEnum.Default;
			this.o._O0o0. = ',';
			this.O0.OOOo0o. = true;
			this.OOOo0O0o__0.oo. = 11;
			this.ShowUpDownButtons = false;
			this.DataType = typeof(string);
			this.o._O0o0. = new o\u3000\u3002\u3000();
			this.oOOo.o.(this.o._O0o0..o_0oooo.0.());
			this.DropDownForm = this.o._O0o0.;
			this.o._O0o0..o_0oooo.0.().Font = this.Font;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			this.DateTimeInput = false;
			this.NumericInput = false;
			base.ExitOnLeftRightKey = ExitOnLeftRightKey.Both;
			base.ExitOnLastChar = true;
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x001ADECD File Offset: 0x001AC0CD
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if (A_0.Msg != 770 || this.O0O0oO._oo_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x001ADEEB File Offset: 0x001AC0EB
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x001ADEF3 File Offset: 0x001AC0F3
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O0.OOOo0o. = A_0;
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x001ADF14 File Offset: 0x001AC114
		public char <<EMPTY_NAME>>()
		{
			return this.o._O0o0.;
		}

		// Token: 0x06003DCE RID: 15822 RVA: 0x001ADF1C File Offset: 0x001AC11C
		public void <<EMPTY_NAME>>(char A_0)
		{
			this.o._O0o0. = A_0;
			this.o._O0o0..o_0oooo.0.().Separator = Conversions.ToString(A_0);
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x001ADF3B File Offset: 0x001AC13B
		public bool <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x001ADF43 File Offset: 0x001AC143
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0.OOOo0o. = A_0;
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x001ADF4C File Offset: 0x001AC14C
		public CheckedListBox.ObjectCollection <<EMPTY_NAME>>()
		{
			return this.o0oo._.().Items;
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x001ADF59 File Offset: 0x001AC159
		public CheckedListBox.CheckedItemCollection <<EMPTY_NAME>>()
		{
			return this.o0oo._.().CheckedItems;
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x001ADF66 File Offset: 0x001AC166
		public string <<EMPTY_NAME>>()
		{
			return this.o0oo._.().DisplayMember;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x001ADF73 File Offset: 0x001AC173
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oo._.().DisplayMember = A_0;
		}

		// Token: 0x06003DD5 RID: 15829 RVA: 0x001ADF81 File Offset: 0x001AC181
		public string <<EMPTY_NAME>>()
		{
			return this.o0oo._.().ValueMember;
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x001ADF8E File Offset: 0x001AC18E
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oo._.().ValueMember = A_0;
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x001ADF9C File Offset: 0x001AC19C
		public object <<EMPTY_NAME>>()
		{
			return this.o0oo._.().DataSource;
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x001ADFAC File Offset: 0x001AC1AC
		public void <<EMPTY_NAME>>(object A_0)
		{
			string a_ = this.oo_oOO_._.();
			this.o0oo._.().DataSource = RuntimeHelpers.GetObjectValue(A_0);
			this.Oo0.O00Oo0O_0o.(a_);
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x001ADFD8 File Offset: 0x001AC1D8
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().MultiColumn;
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x001ADFE5 File Offset: 0x001AC1E5
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().MultiColumn = A_0;
		}

		// Token: 0x06003DDB RID: 15835 RVA: 0x001ADFF3 File Offset: 0x001AC1F3
		public int <<EMPTY_NAME>>()
		{
			return this.o0oo._.().ColumnWidth;
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x001AE000 File Offset: 0x001AC200
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0oo._.().ColumnWidth = A_0;
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x001AE00E File Offset: 0x001AC20E
		public int <<EMPTY_NAME>>()
		{
			return this.O0.OOOo0o.;
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x001AE016 File Offset: 0x001AC216
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O0.OOOo0o. = A_0;
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x001AE01F File Offset: 0x001AC21F
		public int <<EMPTY_NAME>>()
		{
			return this.o0oo_.__.;
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x001AE027 File Offset: 0x001AC227
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0oo_.__. = A_0;
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x001AE030 File Offset: 0x001AC230
		public int <<EMPTY_NAME>>()
		{
			return this.OOOo0O0o__0.oo.;
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x001AE038 File Offset: 0x001AC238
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.OOOo0O0o__0.oo. = A_0;
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x001AE041 File Offset: 0x001AC241
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().CheckOnClick;
		}

		// Token: 0x06003DE4 RID: 15844 RVA: 0x001AE04E File Offset: 0x001AC24E
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().CheckOnClick = A_0;
		}

		// Token: 0x06003DE5 RID: 15845 RVA: 0x001AE05C File Offset: 0x001AC25C
		internal void <<EMPTY_NAME>>()
		{
			if (this.o_o_.0_O0oOO__.() == 0)
			{
				this.o._O0o0..Width = Math.Max(168, base.Width);
			}
			else
			{
				this.o._O0o0..Width = Math.Max(131, this.o_o_.0_O0oOO__.());
			}
			if (!this.O_OO_0O.oo.())
			{
				int num = Math.Min(this.O___O_OO_0.0.(), Math.Max(1, this.o0oo._.().Items.Count));
				this.o._O0o0..o_0oooo.0.().Height = this.o._O0o0..o_0oooo.0.().ItemHeight * num + 4;
				this.o._O0o0..Height = this.o._O0o0..o_0oooo.0.().Height + 32;
				return;
			}
			if (this.oo_oOO_._.() > 0)
			{
				float num2 = (float)this.o0oo._.().ItemHeight;
				if (num2 == 12f && this.o0oo._.().Font.Size != 9f)
				{
					num2 = this.o0oo._.().Font.Size / 9f * 12f;
				}
				int num3 = (int)Convert.ToInt16(Math.Floor((double)(this.oo_oOO_._.() - 36) / (double)this.o._O0o0..o_0oooo.0.().ItemHeight));
				num3 = Math.Max(1, num3);
				this.o._O0o0..o_0oooo.0.().Height = (int)Math.Round((double)(num2 * (float)num3 + 4f));
				this.o._O0o0..Height = this.o._O0o0..o_0oooo.0.().Height + 32;
			}
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x001AE1DC File Offset: 0x001AC3DC
		public int <<EMPTY_NAME>>()
		{
			int result;
			if (base.DroppedDown)
			{
				result = this.o0oo._.().SelectedIndex;
			}
			else if (this.Value == null)
			{
				result = -1;
			}
			else if (this.O_OO_0O.oo.() == null)
			{
				result = this.oo_oOO_._.().IndexOf(RuntimeHelpers.GetObjectValue(this.Value));
			}
			else
			{
				result = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
			}
			return result;
		}

		// Token: 0x06003DE7 RID: 15847 RVA: 0x001AE24C File Offset: 0x001AC44C
		public void <<EMPTY_NAME>>(int A_0)
		{
			if (base.DroppedDown)
			{
				this.o0oo._.().SelectedIndex = A_0;
				return;
			}
			if (A_0 == -1)
			{
				this.Value = null;
				return;
			}
			if (this.o0oo._.().DataSource == null)
			{
				this.Value = RuntimeHelpers.GetObjectValue(this.o0oo._.().Items[A_0]);
				return;
			}
			this.Value = RuntimeHelpers.GetObjectValue(((DataView)this.O_OO_0O.oo.())[A_0][this.oo0o.o.()]);
		}

		// Token: 0x06003DE8 RID: 15848 RVA: 0x001AE2CC File Offset: 0x001AC4CC
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (base.DroppedDown)
			{
				int selectedIndex = this.o0oo._.().SelectedIndex;
				if (selectedIndex == -1)
				{
					result = null;
				}
				else if (this.O_OO_0O.oo.() == null)
				{
					result = this.o0oo._.().SelectedItem;
				}
				else
				{
					result = new DataRow(((DataView)this.O_OO_0O.oo.())[selectedIndex].Row);
				}
			}
			else
			{
				if (this.Value != null)
				{
					if (this.O_OO_0O.oo.() == null)
					{
						if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(this.Value)))
						{
							return this.Value;
						}
					}
					else
					{
						int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(this.Value));
						if (num >= 0)
						{
							return new DataRow(((DataView)this.O_OO_0O.oo.())[num].Row);
						}
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x001AE3A4 File Offset: 0x001AC5A4
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (base.DroppedDown)
			{
				if (A_0 == null)
				{
					this.o_o.oOOOO0Oo_.(-1);
					return;
				}
				if (this.O_OO_0O.oo.() == null)
				{
					if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
					{
						this.o0oo._.().SelectedIndex = this.oo_oOO_._.().IndexOf(RuntimeHelpers.GetObjectValue(A_0));
						return;
					}
					DataRow dataRow = (DataRow)A_0;
					int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(dataRow[this.oo0o.o.()]));
					if (num >= 0)
					{
						this.o_o.oOOOO0Oo_.(num);
					}
					return;
				}
			}
			else
			{
				if (A_0 == null)
				{
					this.Value = null;
					return;
				}
				if (this.O_OO_0O.oo.() == null)
				{
					if (this.oo_oOO_._.().Contains(RuntimeHelpers.GetObjectValue(A_0)))
					{
						this.Value = RuntimeHelpers.GetObjectValue(A_0);
						return;
					}
				}
				else
				{
					DataRow dataRow2 = (DataRow)A_0;
					if (((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(dataRow2[this.oo0o.o.()])) >= 0)
					{
						this.Value = RuntimeHelpers.GetObjectValue(dataRow2[this.oo0o.o.()]);
					}
				}
			}
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x001AE4B0 File Offset: 0x001AC6B0
		public object <<EMPTY_NAME>>()
		{
			object result;
			if (this.O_OO_0O.oo.() == null)
			{
				result = this.oo0o.o.();
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.oo0o.o.());
				if (objectValue == null)
				{
					result = null;
				}
				else
				{
					result = ((DataRow)objectValue)[this.oo0o.o.()];
				}
			}
			return result;
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x001AE4F4 File Offset: 0x001AC6F4
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (A_0 != null && this.O_OO_0O.oo.() != null)
			{
				int num = ((DataView)this.O_OO_0O.oo.()).Find(RuntimeHelpers.GetObjectValue(A_0));
				if (num >= 0)
				{
					A_0 = new DataRow(((DataView)this.O_OO_0O.oo.())[num].Row);
				}
				else
				{
					A_0 = null;
				}
			}
			this.oOO0OOoo_._0__.(RuntimeHelpers.GetObjectValue(A_0));
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x001AE557 File Offset: 0x001AC757
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo._.().FormattingEnabled;
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x001AE564 File Offset: 0x001AC764
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo._.().FormattingEnabled = A_0;
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x001AE572 File Offset: 0x001AC772
		public void <<EMPTY_NAME>>(int A_0, bool A_1)
		{
			this.o0oo._.().SetItemChecked(A_0, A_1);
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x001AE581 File Offset: 0x001AC781
		public bool <<EMPTY_NAME>>(int A_0)
		{
			return this.o0oo._.().GetItemChecked(A_0);
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x001AE590 File Offset: 0x001AC790
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_o_oo._.();
			if (this.Value == null)
			{
				this.o0oo._.().Value = "";
			}
			else
			{
				this.o0oo._.().Value = this.Value.ToString();
			}
			if (this.DropDownForm != null)
			{
				this.DropDownForm.Owner = null;
			}
		}

		// Token: 0x06003DF1 RID: 15857 RVA: 0x001AE5E7 File Offset: 0x001AC7E7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003DF2 RID: 15858 RVA: 0x001AE601 File Offset: 0x001AC801
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o._O0o0..o_0oooo.0.().Font = this.Font;
		}

		// Token: 0x06003DF3 RID: 15859 RVA: 0x001AE61C File Offset: 0x001AC81C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			this.O_o_oo._.();
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x001AE675 File Offset: 0x001AC875
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!this.O0O0oO._oo_.() && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x001AE697 File Offset: 0x001AC897
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.O0O0oO._oo_.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x001AE6B0 File Offset: 0x001AC8B0
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x001AE6D6 File Offset: 0x001AC8D6
		public new object Value
		{
			get
			{
				object result;
				if (base.Value == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				base.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06003DF8 RID: 15864 RVA: 0x001AE6E4 File Offset: 0x001AC8E4
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			O_0Oo_00o.oo_oO___0__Oo oo_oO___0__Oo = this.o._O0o0.;
			if (oo_oO___0__Oo != null)
			{
				oo_oO___0__Oo(this, A_1);
			}
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x001AE704 File Offset: 0x001AC904
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_0Oo_00o.OOoO oooO = this.o._O0o0.;
			if (oooO != null)
			{
				oooO(this, A_1);
			}
		}

		// Token: 0x06003DFA RID: 15866 RVA: 0x001AE724 File Offset: 0x001AC924
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			O_0Oo_00o.O_0_O0_oO o_0_O0_oO = this.o._O0o0.;
			if (o_0_O0_oO != null)
			{
				o_0_O0_oO(this, A_1);
			}
		}

		// Token: 0x06003DFB RID: 15867 RVA: 0x001AE743 File Offset: 0x001AC943
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.oo_oOO_._.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x001AE75D File Offset: 0x001AC95D
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x001AE765 File Offset: 0x001AC965
		public object Value2
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x001AE773 File Offset: 0x001AC973
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oo_.__.;
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x001AE77B File Offset: 0x001AC97B
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oo_.__. = A_0;
		}

		// Token: 0x04001930 RID: 6448
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001931 RID: 6449
		private char <<EMPTY_NAME>>;

		// Token: 0x04001932 RID: 6450
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001933 RID: 6451
		private int <<EMPTY_NAME>>;

		// Token: 0x04001934 RID: 6452
		private int <<EMPTY_NAME>>;

		// Token: 0x04001935 RID: 6453
		private int <<EMPTY_NAME>>;

		// Token: 0x04001936 RID: 6454
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001937 RID: 6455
		internal o\u3000\u3002\u3000 <<EMPTY_NAME>>;

		// Token: 0x04001938 RID: 6456
		[CompilerGenerated]
		private O_0Oo_00o.oo_oO___0__Oo <<EMPTY_NAME>>;

		// Token: 0x04001939 RID: 6457
		[CompilerGenerated]
		private O_0Oo_00o.OOoO <<EMPTY_NAME>>;

		// Token: 0x0400193A RID: 6458
		[CompilerGenerated]
		private O_0Oo_00o.O_0_O0_oO <<EMPTY_NAME>>;

		// Token: 0x0400193B RID: 6459
		private const int <<EMPTY_NAME>> = 770;

		// Token: 0x0400193C RID: 6460
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003C9 RID: 969
		// (Invoke) Token: 0x06003E03 RID: 15875
		public delegate void oo_oO___0__Oo(object A_0, ItemCheckEventArgs A_1);

		// Token: 0x020003CA RID: 970
		// (Invoke) Token: 0x06003E07 RID: 15879
		public delegate void OOoO(object A_0, EventArgs A_1);

		// Token: 0x020003CB RID: 971
		// (Invoke) Token: 0x06003E0B RID: 15883
		public delegate void O_0_O0_oO(object A_0, ListControlConvertEventArgs A_1);
	}
}
