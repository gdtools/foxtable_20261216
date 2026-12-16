using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Timers;
using System.Windows.Forms;
using Foxtable.My;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003C4 RID: 964
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	[o_00__("0703")]
	public class FormCollection : IEnumerable<Foxtable.WinForm.Form>
	{
		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06003E36 RID: 15926 RVA: 0x001C07D8 File Offset: 0x001BE9D8
		// (set) Token: 0x06003E37 RID: 15927 RVA: 0x001C07E0 File Offset: 0x001BE9E0
		private virtual System.Timers.Timer TT { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06003E38 RID: 15928 RVA: 0x001C07EC File Offset: 0x001BE9EC
		internal FormCollection()
		{
			this.Oo_o._0Oo. = new Dictionary<string, Foxtable.WinForm.Form>();
			this.Oo_o._0Oo. = 90;
			this.Oo_o._0Oo. = false;
			this.Oo_o._0Oo. = DateTime.Now;
			this.o000o.0__0. = "";
			this.TT = new System.Timers.Timer();
			this.TT.Enabled = true;
			this.TT.Interval = 60000.0;
			this.TT.Elapsed += this.Oo_o._0Oo.;
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x001C0874 File Offset: 0x001BEA74
		internal void <<EMPTY_NAME>>()
		{
			this.Oo_o._0Oo..Clear();
			foreach (DataRow a_ in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Select("[Type] = " + Conversions.ToString(229) + "Or [Type] = " + Conversions.ToString(233)))
			{
				this.O.0__OO_oOoOoo.(a_);
			}
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x001C08E4 File Offset: 0x001BEAE4
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			Foxtable.WinForm.Form form = new Foxtable.WinForm.Form(A_0, false);
			if (!this.Oo_o._0Oo..ContainsKey(form.Name))
			{
				this.Oo_o._0Oo..Add(form.Name, form);
			}
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x001C091E File Offset: 0x001BEB1E
		internal void <<EMPTY_NAME>>(string A_0, Foxtable.WinForm.Form A_1)
		{
			this.Oo_o._0Oo..Add(A_0, A_1);
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x001C0930 File Offset: 0x001BEB30
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (Foxtable.WinForm.Form form in this.Oo_o._0Oo..Values)
				{
					form.o_oOOo0.O. = false;
					form.Close();
				}
			}
			finally
			{
				Dictionary<string, Foxtable.WinForm.Form>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					table.CloseRecordGrid();
				}
			}
			finally
			{
				IEnumerator<Table> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x001C09C8 File Offset: 0x001BEBC8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_o._0Oo..Remove(A_0);
		}

		// Token: 0x17000D1D RID: 3357
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Foxtable.WinForm.Form this[string Name]
		{
			get
			{
				Foxtable.WinForm.Form result;
				if (this.Oo_o._0Oo. != null && Operators.CompareString(this.Oo_o._0Oo..Name, Name, true) == 0)
				{
					result = this.Oo_o._0Oo.;
				}
				else if (this.Oo_o._0Oo..ContainsKey(Name))
				{
					if (!this.Oo_o._0Oo. && (DateTime.Now - this.Oo_o._0Oo.).TotalSeconds > 480.0 && !O00O0_oo_.oO_oOoOO0o.O.)
					{
						this.Oo_o._0Oo..Clear();
					}
					result = this.Oo_o._0Oo.[Name];
				}
				else
				{
					try
					{
						foreach (string text in this.Oo_o._0Oo..Keys)
						{
							if (Operators.CompareString(text, Name, true) == 0)
							{
								return this.Oo_o._0Oo.[text];
							}
						}
					}
					finally
					{
						Dictionary<string, Foxtable.WinForm.Form>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					MessageBox.Show("不存在名称为\"" + Name + "\"的窗口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 窗口数量
		/// </summary>
		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06003E3F RID: 15935 RVA: 0x001C0AE8 File Offset: 0x001BECE8
		public int Count
		{
			get
			{
				return this.Oo_o._0Oo..Count;
			}
		}

		/// <summary>
		/// 判断是否存在指定名称的窗口
		/// </summary>
		/// <param name="Name"></param>
		// Token: 0x06003E40 RID: 15936 RVA: 0x001C0AF8 File Offset: 0x001BECF8
		public bool Contains(string Name)
		{
			return (this.Oo_o._0Oo. != null && Operators.CompareString(this.Oo_o._0Oo..Name, Name, true) == 0) || this.Oo_o._0Oo..ContainsKey(Name);
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x001C0B33 File Offset: 0x001BED33
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Foxtable.WinForm.Form> GetEnumerator()
		{
			return (IEnumerator<Foxtable.WinForm.Form>)this.Oo_o._0Oo..Values.GetEnumerator();
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x001C0B4F File Offset: 0x001BED4F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.Oo_o._0Oo..Values.GetEnumerator();
		}

		/// <summary>
		/// 返回活动窗口
		/// </summary>
		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06003E43 RID: 15939 RVA: 0x001C0B6C File Offset: 0x001BED6C
		[o_00__("1547")]
		public Foxtable.WinForm.Form ActiveForm
		{
			get
			{
				if (System.Windows.Forms.Form.ActiveForm == Main.O0.oOO00.)
				{
					System.Windows.Forms.Control control = Main.O0.oOO00..ActiveControl;
					while (control != null)
					{
						if (control is FormPanel)
						{
							if (OO_00oOO.Forms.Contains(control.Name))
							{
								return OO_00oOO.Forms[control.Name];
							}
							break;
						}
						else
						{
							control = control.Parent;
						}
					}
				}
				else if (System.Windows.Forms.Form.ActiveForm != null)
				{
					System.Windows.Forms.Form activeForm = System.Windows.Forms.Form.ActiveForm;
					if (activeForm.Controls.Count > 0 && activeForm.Controls[0] is FormPanel && OO_00oOO.Forms.Contains(activeForm.Controls[0].Name))
					{
						return OO_00oOO.Forms[activeForm.Controls[0].Name];
					}
				}
				return null;
			}
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x001C0C3C File Offset: 0x001BEE3C
		private void <<EMPTY_NAME>>(object A_0, ElapsedEventArgs A_1)
		{
			if (OO_00oOO.SystemReady && !O00O0_oo_.oO_oOoOO0o.O.)
			{
				if (this.oO.0oO00oO0_oO. == 1)
				{
					this.o000o.0__0. = "HKEY_CURRENT_USER\\Software\\" + o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.OO00o0O.O0.().Substring(0, 4), "Tick", "Tick");
					object objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(this.o000o.0__0., "Count", 0));
					if (objectValue != null)
					{
						int.TryParse(objectValue.ToString(), out this.Oo._O_.);
					}
				}
				if (this.oO.0oO00oO0_oO. == 3)
				{
					FormCollection.o000OOO o000OOO = new FormCollection.o000OOO();
					if (this.Oo._O_. > 60)
					{
						O00O0_oo_.O0_.O_00.(true);
					}
					if (this.Oo._O_. > this.Oo_o._0Oo. && !o000OOO.o000o.0__0.())
					{
						try
						{
							foreach (Foxtable.WinForm.Form form in OO_00oOO.Forms)
							{
								bool opened = form.Opened;
							}
						}
						finally
						{
							IEnumerator<Foxtable.WinForm.Form> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						this.Oo._O_. = true;
						O00O0_oo_.OoO.oO0OO. = false;
					}
					this.TT.Enabled = false;
				}
				this.oO.0oO00oO0_oO.++;
			}
		}

		// Token: 0x040019A0 RID: 6560
		private Dictionary<string, Foxtable.WinForm.Form> <<EMPTY_NAME>>;

		// Token: 0x040019A1 RID: 6561
		[AccessedThroughProperty("TT")]
		[CompilerGenerated]
		private System.Timers.Timer <<EMPTY_NAME>>;

		// Token: 0x040019A2 RID: 6562
		private int <<EMPTY_NAME>>;

		// Token: 0x040019A3 RID: 6563
		private bool <<EMPTY_NAME>>;

		// Token: 0x040019A4 RID: 6564
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040019A5 RID: 6565
		private int <<EMPTY_NAME>>;

		// Token: 0x040019A6 RID: 6566
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040019A7 RID: 6567
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040019A8 RID: 6568
		private string <<EMPTY_NAME>>;

		// Token: 0x040019A9 RID: 6569
		private int <<EMPTY_NAME>>;

		// Token: 0x020003C6 RID: 966
		private class o000OOO
		{
			// Token: 0x06003F69 RID: 16233 RVA: 0x001D0DEF File Offset: 0x001CEFEF
			public o000OOO()
			{
				this.o000o.0__0. = O_0_O_00_.OO00o0O.O0.().Substring(8, 4);
				this.Ooo0._000O00Oo. = O_0_O_00_.oO0o._oo0oO.();
				OO_00oOO.Forms.Oo_o._0Oo. = true;
			}

			// Token: 0x06003F6A RID: 16234 RVA: 0x001D0E20 File Offset: 0x001CF020
			internal bool <<EMPTY_NAME>>()
			{
				int num;
				bool result;
				int num5;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					if (Operators.CompareString(this.Ooo0._000O00Oo., "", true) != 0)
					{
						goto IL_25;
					}
					IL_1C:
					num2 = 3;
					result = false;
					goto IL_15A;
					IL_25:
					num2 = 4;
					string ooo0._000O00Oo. = this.Ooo0._000O00Oo.;
					IL_2F:
					num2 = 5;
					this.Ooo0._000O00Oo. = this.Ooo0._000O00Oo..Substring(8, 4);
					IL_44:
					num2 = 6;
					int.TryParse(this.o000o.0__0., out this.o000o.0__0.);
					IL_58:
					num2 = 7;
					this.o000o.0__0. = o__Oo__OOO0_.o__0__.o0o0O_.(this.o000o.0__0., ooo0._000O00Oo..Substring(0, 4), ooo0._000O00Oo..Substring(4, 4));
					IL_7D:
					num2 = 8;
					this.o000o.0__0. = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., this.o000o.0__0.);
					IL_95:
					num2 = 9;
					this.o000o.0__0. = o__Oo__OOO0_.MD5Encrypt(this.o000o.0__0.);
					IL_A9:
					num2 = 10;
					int num3 = 0;
					do
					{
						IL_AF:
						num2 = 11;
						this.O.oO00. += Conversions.ToString((int)((this.o000o.0__0.[num3] - '\u0001') % '\t' + '\u0001'));
						IL_DC:
						num2 = 12;
						num3++;
					}
					while (num3 <= 3);
					IL_EA:
					num2 = 13;
					int.TryParse(this.O.oO00., out this.o000o.0__0.);
					IL_FF:
					num2 = 14;
					int.TryParse(this.Ooo0._000O00Oo., out this.Ooo0._000O00Oo.);
					IL_114:
					num2 = 15;
					if (o_0_oOO__.OO00o._O_O__oO.(this.o000o.0__0. + this.Ooo0._000O00Oo.) != 1008829567 && o_0_oOO__.OO00o._O_O__oO.(Math.Abs(this.o000o.0__0. - this.Ooo0._000O00Oo.)) != 1008829567)
					{
						goto IL_155;
					}
					IL_14E:
					num2 = 16;
					result = true;
					goto IL_15A;
					IL_155:
					num2 = 18;
					result = false;
					IL_15A:
					goto IL_1F8;
					IL_15F:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_1B9:
					goto IL_1ED;
					IL_1BB:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_1CB:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_1BB;
				}
				IL_1ED:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_1F8:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x040019DB RID: 6619
			private string <<EMPTY_NAME>>;

			// Token: 0x040019DC RID: 6620
			private string <<EMPTY_NAME>>;

			// Token: 0x040019DD RID: 6621
			private int <<EMPTY_NAME>>;

			// Token: 0x040019DE RID: 6622
			private int <<EMPTY_NAME>>;

			// Token: 0x040019DF RID: 6623
			private string <<EMPTY_NAME>>;
		}
	}
}
