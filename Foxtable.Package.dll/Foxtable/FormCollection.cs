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
	// Token: 0x020003B4 RID: 948
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0703")]
	public class FormCollection : IEnumerable<Foxtable.WinForm.Form>
	{
		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x0019AE04 File Offset: 0x00199004
		// (set) Token: 0x06003BC9 RID: 15305 RVA: 0x0019AE0C File Offset: 0x0019900C
		private virtual System.Timers.Timer TT { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06003BCA RID: 15306 RVA: 0x0019AE18 File Offset: 0x00199018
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

		// Token: 0x06003BCB RID: 15307 RVA: 0x0019AEA0 File Offset: 0x001990A0
		internal void <<EMPTY_NAME>>()
		{
			this.Oo_o._0Oo..Clear();
			foreach (DataRow a_ in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Select("[Type] = " + Conversions.ToString(229) + "Or [Type] = " + Conversions.ToString(233)))
			{
				this.O.0__OO_oOoOoo.(a_);
			}
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x0019AF10 File Offset: 0x00199110
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			Foxtable.WinForm.Form form = new Foxtable.WinForm.Form(A_0, false);
			if (!this.Oo_o._0Oo..ContainsKey(form.Name))
			{
				this.Oo_o._0Oo..Add(form.Name, form);
			}
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x0019AF4A File Offset: 0x0019914A
		internal void <<EMPTY_NAME>>(string A_0, Foxtable.WinForm.Form A_1)
		{
			this.Oo_o._0Oo..Add(A_0, A_1);
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x0019AF5C File Offset: 0x0019915C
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

		// Token: 0x06003BCF RID: 15311 RVA: 0x0019AFF4 File Offset: 0x001991F4
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_o._0Oo..Remove(A_0);
		}

		// Token: 0x17000D18 RID: 3352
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

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06003BD1 RID: 15313 RVA: 0x0019B114 File Offset: 0x00199314
		public int Count
		{
			get
			{
				return this.Oo_o._0Oo..Count;
			}
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x0019B124 File Offset: 0x00199324
		public bool Contains(string Name)
		{
			return (this.Oo_o._0Oo. != null && Operators.CompareString(this.Oo_o._0Oo..Name, Name, true) == 0) || this.Oo_o._0Oo..ContainsKey(Name);
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x0019B15F File Offset: 0x0019935F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Foxtable.WinForm.Form> GetEnumerator()
		{
			return (IEnumerator<Foxtable.WinForm.Form>)this.Oo_o._0Oo..Values.GetEnumerator();
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x0019B17B File Offset: 0x0019937B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.Oo_o._0Oo..Values.GetEnumerator();
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06003BD5 RID: 15317 RVA: 0x0019B198 File Offset: 0x00199398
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

		// Token: 0x06003BD6 RID: 15318 RVA: 0x0019B268 File Offset: 0x00199468
		private void <<EMPTY_NAME>>(object A_0, ElapsedEventArgs A_1)
		{
			if (OO_00oOO.SystemReady && !O00O0_oo_.oO_oOoOO0o.O.)
			{
				if (this.a == 1)
				{
					this.o000o.0__0. = "HKEY_CURRENT_USER\\Software\\" + o__Oo__OOO0_.o__0__.o0o0O_.(O_0_O_00_.OO00o0O.O0.().Substring(0, 4), "Tick", "Tick");
					object objectValue = RuntimeHelpers.GetObjectValue(c.oo0o__o00O._.().Registry.GetValue(this.o000o.0__0., "Count", 0));
					if (objectValue != null)
					{
						int.TryParse(objectValue.ToString(), out this.Oo._O_.);
					}
				}
				if (this.a == 3)
				{
					this.Oo_o._0Oo. = -10;
					FormCollection.o000OOO o000OOO = new FormCollection.o000OOO();
					if (this.Oo._O_. > 60)
					{
						O00O0_oo_.O0_.O_00.(true);
					}
					this.Oo._O_. = 180;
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
				this.a++;
			}
		}

		// Token: 0x040018C6 RID: 6342
		private Dictionary<string, Foxtable.WinForm.Form> <<EMPTY_NAME>>;

		// Token: 0x040018C7 RID: 6343
		[AccessedThroughProperty("TT")]
		[CompilerGenerated]
		private System.Timers.Timer <<EMPTY_NAME>>;

		// Token: 0x040018C8 RID: 6344
		private int <<EMPTY_NAME>>;

		// Token: 0x040018C9 RID: 6345
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018CA RID: 6346
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040018CB RID: 6347
		private int <<EMPTY_NAME>>;

		// Token: 0x040018CC RID: 6348
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040018CD RID: 6349
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040018CE RID: 6350
		private string <<EMPTY_NAME>>;

		// Token: 0x040018CF RID: 6351
		private int a;

		// Token: 0x020003B6 RID: 950
		private class o000OOO
		{
			// Token: 0x06003CFC RID: 15612 RVA: 0x001AB677 File Offset: 0x001A9877
			public o000OOO()
			{
				this.o000o.0__0. = O_0_O_00_.OO00o0O.O0.().Substring(8, 4);
				this.Ooo0._000O00Oo. = O_0_O_00_.oO0o._oo0oO.();
				OO_00oOO.Forms.Oo_o._0Oo. = true;
			}

			// Token: 0x06003CFD RID: 15613 RVA: 0x001AB6A7 File Offset: 0x001A98A7
			internal bool <<EMPTY_NAME>>()
			{
				return true;
			}

			// Token: 0x0400190B RID: 6411
			private string <<EMPTY_NAME>>;

			// Token: 0x0400190C RID: 6412
			private string <<EMPTY_NAME>>;

			// Token: 0x0400190D RID: 6413
			private int <<EMPTY_NAME>>;

			// Token: 0x0400190E RID: 6414
			private int <<EMPTY_NAME>>;

			// Token: 0x0400190F RID: 6415
			private string <<EMPTY_NAME>>;
		}
	}
}
