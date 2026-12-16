using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002CB RID: 715
	[o_00__("1410")]
	[ComVisible(true)]
	public class FTPClient
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06002620 RID: 9760 RVA: 0x00103728 File Offset: 0x00101928
		// (remove) Token: 0x06002621 RID: 9761 RVA: 0x00103760 File Offset: 0x00101960
		internal event FTPClient.O0__00OO0_O DownloadProgressChanged
		{
			[CompilerGenerated]
			add
			{
				FTPClient.O0__00OO0_O o0__00OO0_O = this.OO.oo_O_OO.;
				FTPClient.O0__00OO0_O o0__00OO0_O2;
				do
				{
					o0__00OO0_O2 = o0__00OO0_O;
					FTPClient.O0__00OO0_O value2 = (FTPClient.O0__00OO0_O)Delegate.Combine(o0__00OO0_O2, value);
					o0__00OO0_O = Interlocked.CompareExchange<FTPClient.O0__00OO0_O>(ref this.OO.oo_O_OO., value2, o0__00OO0_O2);
				}
				while (o0__00OO0_O != o0__00OO0_O2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.O0__00OO0_O o0__00OO0_O = this.OO.oo_O_OO.;
				FTPClient.O0__00OO0_O o0__00OO0_O2;
				do
				{
					o0__00OO0_O2 = o0__00OO0_O;
					FTPClient.O0__00OO0_O value2 = (FTPClient.O0__00OO0_O)Delegate.Remove(o0__00OO0_O2, value);
					o0__00OO0_O = Interlocked.CompareExchange<FTPClient.O0__00OO0_O>(ref this.OO.oo_O_OO., value2, o0__00OO0_O2);
				}
				while (o0__00OO0_O != o0__00OO0_O2);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06002622 RID: 9762 RVA: 0x00103798 File Offset: 0x00101998
		// (remove) Token: 0x06002623 RID: 9763 RVA: 0x001037D0 File Offset: 0x001019D0
		internal event FTPClient.o00o_O DownloadCompleted
		{
			[CompilerGenerated]
			add
			{
				FTPClient.o00o_O o00o_O = this.OO.oo_O_OO.;
				FTPClient.o00o_O o00o_O2;
				do
				{
					o00o_O2 = o00o_O;
					FTPClient.o00o_O value2 = (FTPClient.o00o_O)Delegate.Combine(o00o_O2, value);
					o00o_O = Interlocked.CompareExchange<FTPClient.o00o_O>(ref this.OO.oo_O_OO., value2, o00o_O2);
				}
				while (o00o_O != o00o_O2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.o00o_O o00o_O = this.OO.oo_O_OO.;
				FTPClient.o00o_O o00o_O2;
				do
				{
					o00o_O2 = o00o_O;
					FTPClient.o00o_O value2 = (FTPClient.o00o_O)Delegate.Remove(o00o_O2, value);
					o00o_O = Interlocked.CompareExchange<FTPClient.o00o_O>(ref this.OO.oo_O_OO., value2, o00o_O2);
				}
				while (o00o_O != o00o_O2);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06002624 RID: 9764 RVA: 0x00103808 File Offset: 0x00101A08
		// (remove) Token: 0x06002625 RID: 9765 RVA: 0x00103840 File Offset: 0x00101A40
		internal event FTPClient.o_O000O_0oo0 DownloadError
		{
			[CompilerGenerated]
			add
			{
				FTPClient.o_O000O_0oo0 o_O000O_0oo = this.OO.oo_O_OO.;
				FTPClient.o_O000O_0oo0 o_O000O_0oo2;
				do
				{
					o_O000O_0oo2 = o_O000O_0oo;
					FTPClient.o_O000O_0oo0 value2 = (FTPClient.o_O000O_0oo0)Delegate.Combine(o_O000O_0oo2, value);
					o_O000O_0oo = Interlocked.CompareExchange<FTPClient.o_O000O_0oo0>(ref this.OO.oo_O_OO., value2, o_O000O_0oo2);
				}
				while (o_O000O_0oo != o_O000O_0oo2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.o_O000O_0oo0 o_O000O_0oo = this.OO.oo_O_OO.;
				FTPClient.o_O000O_0oo0 o_O000O_0oo2;
				do
				{
					o_O000O_0oo2 = o_O000O_0oo;
					FTPClient.o_O000O_0oo0 value2 = (FTPClient.o_O000O_0oo0)Delegate.Remove(o_O000O_0oo2, value);
					o_O000O_0oo = Interlocked.CompareExchange<FTPClient.o_O000O_0oo0>(ref this.OO.oo_O_OO., value2, o_O000O_0oo2);
				}
				while (o_O000O_0oo != o_O000O_0oo2);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06002626 RID: 9766 RVA: 0x00103878 File Offset: 0x00101A78
		// (remove) Token: 0x06002627 RID: 9767 RVA: 0x001038B0 File Offset: 0x00101AB0
		internal event FTPClient.O_00O_OOo00 UploadProgressChanged
		{
			[CompilerGenerated]
			add
			{
				FTPClient.O_00O_OOo00 o_00O_OOo = this.OOO0_o0.O_O.;
				FTPClient.O_00O_OOo00 o_00O_OOo2;
				do
				{
					o_00O_OOo2 = o_00O_OOo;
					FTPClient.O_00O_OOo00 value2 = (FTPClient.O_00O_OOo00)Delegate.Combine(o_00O_OOo2, value);
					o_00O_OOo = Interlocked.CompareExchange<FTPClient.O_00O_OOo00>(ref this.OOO0_o0.O_O., value2, o_00O_OOo2);
				}
				while (o_00O_OOo != o_00O_OOo2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.O_00O_OOo00 o_00O_OOo = this.OOO0_o0.O_O.;
				FTPClient.O_00O_OOo00 o_00O_OOo2;
				do
				{
					o_00O_OOo2 = o_00O_OOo;
					FTPClient.O_00O_OOo00 value2 = (FTPClient.O_00O_OOo00)Delegate.Remove(o_00O_OOo2, value);
					o_00O_OOo = Interlocked.CompareExchange<FTPClient.O_00O_OOo00>(ref this.OOO0_o0.O_O., value2, o_00O_OOo2);
				}
				while (o_00O_OOo != o_00O_OOo2);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06002628 RID: 9768 RVA: 0x001038E8 File Offset: 0x00101AE8
		// (remove) Token: 0x06002629 RID: 9769 RVA: 0x00103920 File Offset: 0x00101B20
		internal event FTPClient.Oo_O0_0 UploadCompleted
		{
			[CompilerGenerated]
			add
			{
				FTPClient.Oo_O0_0 oo_O0_ = this.OoOOO_000._0_.;
				FTPClient.Oo_O0_0 oo_O0_2;
				do
				{
					oo_O0_2 = oo_O0_;
					FTPClient.Oo_O0_0 value2 = (FTPClient.Oo_O0_0)Delegate.Combine(oo_O0_2, value);
					oo_O0_ = Interlocked.CompareExchange<FTPClient.Oo_O0_0>(ref this.OoOOO_000._0_., value2, oo_O0_2);
				}
				while (oo_O0_ != oo_O0_2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.Oo_O0_0 oo_O0_ = this.OoOOO_000._0_.;
				FTPClient.Oo_O0_0 oo_O0_2;
				do
				{
					oo_O0_2 = oo_O0_;
					FTPClient.Oo_O0_0 value2 = (FTPClient.Oo_O0_0)Delegate.Remove(oo_O0_2, value);
					oo_O0_ = Interlocked.CompareExchange<FTPClient.Oo_O0_0>(ref this.OoOOO_000._0_., value2, oo_O0_2);
				}
				while (oo_O0_ != oo_O0_2);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600262A RID: 9770 RVA: 0x00103958 File Offset: 0x00101B58
		// (remove) Token: 0x0600262B RID: 9771 RVA: 0x00103990 File Offset: 0x00101B90
		internal event FTPClient.oo00Oo_ UploadError
		{
			[CompilerGenerated]
			add
			{
				FTPClient.oo00Oo_ oo00Oo_ = this.OoOOO_000._0_.;
				FTPClient.oo00Oo_ oo00Oo_2;
				do
				{
					oo00Oo_2 = oo00Oo_;
					FTPClient.oo00Oo_ value2 = (FTPClient.oo00Oo_)Delegate.Combine(oo00Oo_2, value);
					oo00Oo_ = Interlocked.CompareExchange<FTPClient.oo00Oo_>(ref this.OoOOO_000._0_., value2, oo00Oo_2);
				}
				while (oo00Oo_ != oo00Oo_2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.oo00Oo_ oo00Oo_ = this.OoOOO_000._0_.;
				FTPClient.oo00Oo_ oo00Oo_2;
				do
				{
					oo00Oo_2 = oo00Oo_;
					FTPClient.oo00Oo_ value2 = (FTPClient.oo00Oo_)Delegate.Remove(oo00Oo_2, value);
					oo00Oo_ = Interlocked.CompareExchange<FTPClient.oo00Oo_>(ref this.OoOOO_000._0_., value2, oo00Oo_2);
				}
				while (oo00Oo_ != oo00Oo_2);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600262C RID: 9772 RVA: 0x001039C8 File Offset: 0x00101BC8
		// (remove) Token: 0x0600262D RID: 9773 RVA: 0x00103A00 File Offset: 0x00101C00
		internal event FTPClient.oo00_0Oo0o0 ServerConnected
		{
			[CompilerGenerated]
			add
			{
				FTPClient.oo00_0Oo0o0 oo00_0Oo0o = this.OoOOO_000._0_.;
				FTPClient.oo00_0Oo0o0 oo00_0Oo0o2;
				do
				{
					oo00_0Oo0o2 = oo00_0Oo0o;
					FTPClient.oo00_0Oo0o0 value2 = (FTPClient.oo00_0Oo0o0)Delegate.Combine(oo00_0Oo0o2, value);
					oo00_0Oo0o = Interlocked.CompareExchange<FTPClient.oo00_0Oo0o0>(ref this.OoOOO_000._0_., value2, oo00_0Oo0o2);
				}
				while (oo00_0Oo0o != oo00_0Oo0o2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.oo00_0Oo0o0 oo00_0Oo0o = this.OoOOO_000._0_.;
				FTPClient.oo00_0Oo0o0 oo00_0Oo0o2;
				do
				{
					oo00_0Oo0o2 = oo00_0Oo0o;
					FTPClient.oo00_0Oo0o0 value2 = (FTPClient.oo00_0Oo0o0)Delegate.Remove(oo00_0Oo0o2, value);
					oo00_0Oo0o = Interlocked.CompareExchange<FTPClient.oo00_0Oo0o0>(ref this.OoOOO_000._0_., value2, oo00_0Oo0o2);
				}
				while (oo00_0Oo0o != oo00_0Oo0o2);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600262E RID: 9774 RVA: 0x00103A38 File Offset: 0x00101C38
		// (remove) Token: 0x0600262F RID: 9775 RVA: 0x00103A70 File Offset: 0x00101C70
		internal event FTPClient.Oooo_000O ShowMessage
		{
			[CompilerGenerated]
			add
			{
				FTPClient.Oooo_000O oooo_000O = this.OoOOO_000._0_.;
				FTPClient.Oooo_000O oooo_000O2;
				do
				{
					oooo_000O2 = oooo_000O;
					FTPClient.Oooo_000O value2 = (FTPClient.Oooo_000O)Delegate.Combine(oooo_000O2, value);
					oooo_000O = Interlocked.CompareExchange<FTPClient.Oooo_000O>(ref this.OoOOO_000._0_., value2, oooo_000O2);
				}
				while (oooo_000O != oooo_000O2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.Oooo_000O oooo_000O = this.OoOOO_000._0_.;
				FTPClient.Oooo_000O oooo_000O2;
				do
				{
					oooo_000O2 = oooo_000O;
					FTPClient.Oooo_000O value2 = (FTPClient.Oooo_000O)Delegate.Remove(oooo_000O2, value);
					oooo_000O = Interlocked.CompareExchange<FTPClient.Oooo_000O>(ref this.OoOOO_000._0_., value2, oooo_000O2);
				}
				while (oooo_000O != oooo_000O2);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06002630 RID: 9776 RVA: 0x00103AA8 File Offset: 0x00101CA8
		// (remove) Token: 0x06002631 RID: 9777 RVA: 0x00103AE0 File Offset: 0x00101CE0
		internal event FTPClient.OO_ ShowError
		{
			[CompilerGenerated]
			add
			{
				FTPClient.OO_ oo_ = this.OoOOO_000._0_.;
				FTPClient.OO_ oo_2;
				do
				{
					oo_2 = oo_;
					FTPClient.OO_ value2 = (FTPClient.OO_)Delegate.Combine(oo_2, value);
					oo_ = Interlocked.CompareExchange<FTPClient.OO_>(ref this.OoOOO_000._0_., value2, oo_2);
				}
				while (oo_ != oo_2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.OO_ oo_ = this.OoOOO_000._0_.;
				FTPClient.OO_ oo_2;
				do
				{
					oo_2 = oo_;
					FTPClient.OO_ value2 = (FTPClient.OO_)Delegate.Remove(oo_2, value);
					oo_ = Interlocked.CompareExchange<FTPClient.OO_>(ref this.OoOOO_000._0_., value2, oo_2);
				}
				while (oo_ != oo_2);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06002632 RID: 9778 RVA: 0x00103B18 File Offset: 0x00101D18
		// (remove) Token: 0x06002633 RID: 9779 RVA: 0x00103B50 File Offset: 0x00101D50
		internal event FTPClient.oOOooO__0_00 FileCompared
		{
			[CompilerGenerated]
			add
			{
				FTPClient.oOOooO__0_00 oOOooO__0_ = this.OO.oo_O_OO.;
				FTPClient.oOOooO__0_00 oOOooO__0_2;
				do
				{
					oOOooO__0_2 = oOOooO__0_;
					FTPClient.oOOooO__0_00 value2 = (FTPClient.oOOooO__0_00)Delegate.Combine(oOOooO__0_2, value);
					oOOooO__0_ = Interlocked.CompareExchange<FTPClient.oOOooO__0_00>(ref this.OO.oo_O_OO., value2, oOOooO__0_2);
				}
				while (oOOooO__0_ != oOOooO__0_2);
			}
			[CompilerGenerated]
			remove
			{
				FTPClient.oOOooO__0_00 oOOooO__0_ = this.OO.oo_O_OO.;
				FTPClient.oOOooO__0_00 oOOooO__0_2;
				do
				{
					oOOooO__0_2 = oOOooO__0_;
					FTPClient.oOOooO__0_00 value2 = (FTPClient.oOOooO__0_00)Delegate.Remove(oOOooO__0_2, value);
					oOOooO__0_ = Interlocked.CompareExchange<FTPClient.oOOooO__0_00>(ref this.OO.oo_O_OO., value2, oOOooO__0_2);
				}
				while (oOOooO__0_ != oOOooO__0_2);
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x00103B85 File Offset: 0x00101D85
		// (set) Token: 0x06002635 RID: 9781 RVA: 0x00103B90 File Offset: 0x00101D90
		private virtual System.Timers.Timer Timer
		{
			[CompilerGenerated]
			get
			{
				return this.O_00__Oo.oO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ElapsedEventHandler value2 = new ElapsedEventHandler(this.ooo0000.OOO0.);
				System.Timers.Timer o_00__Oo.oO. = this.O_00__Oo.oO.;
				if (o_00__Oo.oO. != null)
				{
					o_00__Oo.oO..Elapsed -= value2;
				}
				this.O_00__Oo.oO. = value;
				o_00__Oo.oO. = this.O_00__Oo.oO.;
				if (o_00__Oo.oO. != null)
				{
					o_00__Oo.oO..Elapsed += value2;
				}
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x00103BD3 File Offset: 0x00101DD3
		// (set) Token: 0x06002637 RID: 9783 RVA: 0x00103BDC File Offset: 0x00101DDC
		private virtual Form MainForm
		{
			[CompilerGenerated]
			get
			{
				return this.OO_ooO.O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				FormClosedEventHandler value2 = new FormClosedEventHandler(this.O_oO__0.oooOO.);
				Form oo_ooO.O. = this.OO_ooO.O.;
				if (oo_ooO.O. != null)
				{
					oo_ooO.O..FormClosed -= value2;
				}
				this.OO_ooO.O. = value;
				oo_ooO.O. = this.OO_ooO.O.;
				if (oo_ooO.O. != null)
				{
					oo_ooO.O..FormClosed += value2;
				}
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x00103C20 File Offset: 0x00101E20
		public FTPClient()
		{
			this.O_00__Oo.oO. = 512;
			this.O00_O.O__o. = 51200;
			this.oo_Oo_.0Oo_O. = 21;
			this.O0O.Ooo. = 0;
			this.o__.0Oo. = 0;
			this.OoO.oO. = false;
			this.o_.0_ooO. = false;
			this.O_00__Oo.oO. = new byte[this.O_00__Oo.oO. + 1];
			this.O00_O.O__o. = new byte[this.O00_O.O__o. + 1];
			this.O_00__Oo.oO. = null;
			this.OOo0.o0Oooo__. = 20;
			this.o00o.o. = true;
			this.oo.OOO0O_0o. = true;
			this.oo.___0_. = true;
			this.oOoOo_OOo.O. = true;
			this.O0OO_0_.__o. = true;
			this.O_00.O_. = true;
			this.Timer = new System.Timers.Timer();
			this.oo_OO_.o00__. = true;
			this.OO.oo_O_OO. = new Dictionary<string, List<string>>();
			this.O_00__Oo.oO. = new List<string>();
			this.oO0O._0OOO0_O. = false;
			this.Timer.Interval = 1000.0;
			this.Timer.Enabled = false;
			this.MainForm = OO_00oOO.BaseMainForm;
			this.OoO.oO. = Encoding.GetEncoding("gb2312");
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00103D36 File Offset: 0x00101F36
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FTPClient(string A_0, string A_1, string A_2, Encoding A_3 = null) : this()
		{
			this.OO_ooO.O. = A_0;
			this.oooo0O.0O0__. = A_1;
			this.o._o0OO__o0_. = A_2;
			if (A_3 == null)
			{
				this.OoO.oO. = Encoding.GetEncoding("gb2312");
				return;
			}
			this.OoO.oO. = A_3;
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00103D70 File Offset: 0x00101F70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FTPClient(string A_0, string A_1, string A_2, int A_3, int A_4, Encoding A_5 = null) : this()
		{
			this.OO_ooO.O. = A_0;
			this.oooo0O.0O0__. = A_1;
			this.o._o0OO__o0_. = A_2;
			this.OOo0.o0Oooo__. = A_3;
			this.oo_Oo_.0Oo_O. = A_4;
			if (A_5 == null)
			{
				this.OoO.oO. = Encoding.GetEncoding("gb2312");
				return;
			}
			this.OoO.oO. = A_5;
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x00103DC5 File Offset: 0x00101FC5
		// (set) Token: 0x0600263C RID: 9788 RVA: 0x00103DD0 File Offset: 0x00101FD0
		public bool Connected
		{
			get
			{
				return this.OoO.oO.;
			}
			internal set
			{
				lock (this)
				{
					if (this.OoO.oO. != value)
					{
						this.OoO.oO. = value;
						this.Timer.Enabled = value;
						if (!value && this.AsyncState != o__o0_O0.O0oo.0. && this.O_00__Oo.oO. != null && this.O_00__Oo.oO..IsAlive)
						{
							this.O_00__Oo.oO..Abort();
						}
					}
				}
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x00103E4C File Offset: 0x0010204C
		// (set) Token: 0x0600263E RID: 9790 RVA: 0x00103E7A File Offset: 0x0010207A
		internal o__o0_O0 AsyncState
		{
			get
			{
				o__o0_O0 result;
				if (this.O_00__Oo.oO. != null && this.O_00__Oo.oO..IsAlive)
				{
					result = o__o0_O0.Oo.00_.;
				}
				else
				{
					result = this.OoO.oO.;
				}
				return result;
			}
			set
			{
				this.OoO.oO. = value;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x00103E83 File Offset: 0x00102083
		// (set) Token: 0x06002640 RID: 9792 RVA: 0x00103E8B File Offset: 0x0010208B
		public int Port
		{
			get
			{
				return this.oo_Oo_.0Oo_O.;
			}
			set
			{
				this.oo_Oo_.0Oo_O. = value;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x00103E94 File Offset: 0x00102094
		// (set) Token: 0x06002642 RID: 9794 RVA: 0x00103E9C File Offset: 0x0010209C
		public int Timeout
		{
			get
			{
				return this.OOo0.o0Oooo__.;
			}
			set
			{
				this.OOo0.o0Oooo__. = value;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06002643 RID: 9795 RVA: 0x00103EA5 File Offset: 0x001020A5
		// (set) Token: 0x06002644 RID: 9796 RVA: 0x00103EAD File Offset: 0x001020AD
		public string Host
		{
			get
			{
				return this.OO_ooO.O.;
			}
			set
			{
				this.OO_ooO.O. = value;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x00103EB6 File Offset: 0x001020B6
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x00103EBE File Offset: 0x001020BE
		public string Account
		{
			get
			{
				return this.oooo0O.0O0__.;
			}
			set
			{
				this.oooo0O.0O0__. = value;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x00103EC7 File Offset: 0x001020C7
		// (set) Token: 0x06002648 RID: 9800 RVA: 0x00103ECF File Offset: 0x001020CF
		public string Password
		{
			get
			{
				return this.o._o0OO__o0_.;
			}
			set
			{
				this.o._o0OO__o0_. = value;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x00103ED8 File Offset: 0x001020D8
		// (set) Token: 0x0600264A RID: 9802 RVA: 0x00103EE0 File Offset: 0x001020E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool BinaryMode
		{
			get
			{
				return this.o_.0_ooO.;
			}
			set
			{
				if (this.o_.0_ooO. != value)
				{
					if (value)
					{
						this.Oo_O.O_000.("TYPE I");
					}
					else
					{
						this.Oo_O.O_000.("TYPE A");
					}
					if (this.o__.0Oo. != 200)
					{
						FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
						if (ooOOO_000._0_. != null)
						{
							ooOOO_000._0_.("二进制模式设置失败", this.ooooO_Oo._.);
						}
					}
				}
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x00103F39 File Offset: 0x00102139
		// (set) Token: 0x0600264C RID: 9804 RVA: 0x00103F48 File Offset: 0x00102148
		public bool UTF8
		{
			get
			{
				return this.OoO.oO. == Encoding.UTF8;
			}
			set
			{
				if (value)
				{
					this.OoO.oO. = Encoding.UTF8;
					return;
				}
				this.OoO.oO. = Encoding.GetEncoding("gb2312");
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x00103F69 File Offset: 0x00102169
		// (set) Token: 0x0600264E RID: 9806 RVA: 0x00103F71 File Offset: 0x00102171
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int BufferSize
		{
			get
			{
				return this.O_00__Oo.oO.;
			}
			set
			{
				if (value < 512)
				{
					value = 512;
				}
				this.O_00__Oo.oO. = value;
				this.O_00__Oo.oO. = new byte[this.O_00__Oo.oO. + 1];
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x00103F9C File Offset: 0x0010219C
		// (set) Token: 0x06002650 RID: 9808 RVA: 0x00103FA4 File Offset: 0x001021A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int UploadBufferSize
		{
			get
			{
				return this.O00_O.O__o.;
			}
			set
			{
				if (value < 512)
				{
					value = 512;
				}
				this.O00_O.O__o. = value;
				this.O00_O.O__o. = new byte[this.O00_O.O__o. + 1];
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x00103FCF File Offset: 0x001021CF
		// (set) Token: 0x06002652 RID: 9810 RVA: 0x00103FD7 File Offset: 0x001021D7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShowUI
		{
			get
			{
				return this.o._o0OO__o0_.;
			}
			set
			{
				this.o._o0OO__o0_. = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x00103FE0 File Offset: 0x001021E0
		// (set) Token: 0x06002654 RID: 9812 RVA: 0x00103FE8 File Offset: 0x001021E8
		public string RootDir
		{
			get
			{
				return this.O0OO_0_.__o.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					value = "/" + value.Trim(new char[]
					{
						'/'
					}).Trim(new char[]
					{
						'\\'
					}) + "/";
					value = value.Replace("\\", "/");
				}
				this.O0OO_0_.__o. = value;
				if (this.Connected)
				{
					this.ChangeDir(value);
				}
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x0010405E File Offset: 0x0010225E
		// (set) Token: 0x06002656 RID: 9814 RVA: 0x00104066 File Offset: 0x00102266
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string LocalDir
		{
			get
			{
				return this.O_o0.o0.;
			}
			set
			{
				this.O_o0.o0. = value;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002657 RID: 9815 RVA: 0x0010406F File Offset: 0x0010226F
		// (set) Token: 0x06002658 RID: 9816 RVA: 0x00104077 File Offset: 0x00102277
		public bool UploadEnabled
		{
			get
			{
				return this.o00o.o.;
			}
			set
			{
				this.o00o.o. = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002659 RID: 9817 RVA: 0x00104080 File Offset: 0x00102280
		// (set) Token: 0x0600265A RID: 9818 RVA: 0x00104088 File Offset: 0x00102288
		public bool DownloadEnabled
		{
			get
			{
				return this.oo.OOO0O_0o.;
			}
			set
			{
				this.oo.OOO0O_0o. = value;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x0600265B RID: 9819 RVA: 0x00104091 File Offset: 0x00102291
		// (set) Token: 0x0600265C RID: 9820 RVA: 0x00104099 File Offset: 0x00102299
		public bool RenameEnabled
		{
			get
			{
				return this.oo.___0_.;
			}
			set
			{
				this.oo.___0_. = value;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x001040A2 File Offset: 0x001022A2
		// (set) Token: 0x0600265E RID: 9822 RVA: 0x001040AA File Offset: 0x001022AA
		public bool DeleteEnabled
		{
			get
			{
				return this.oOoOo_OOo.O.;
			}
			set
			{
				this.oOoOo_OOo.O. = value;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x001040B3 File Offset: 0x001022B3
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x001040BB File Offset: 0x001022BB
		public bool MakerDirEnabled
		{
			get
			{
				return this.O0OO_0_.__o.;
			}
			set
			{
				this.O0OO_0_.__o. = value;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x001040C4 File Offset: 0x001022C4
		// (set) Token: 0x06002662 RID: 9826 RVA: 0x001040CC File Offset: 0x001022CC
		public bool OpenFileEnabled
		{
			get
			{
				return this.O_00.O_.;
			}
			set
			{
				this.O_00.O_. = value;
			}
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x001040D8 File Offset: 0x001022D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void OpenManager(params object[] args)
		{
			k0 k;
			if (args.Length == 0)
			{
				k = new k0(this, this.RootDir);
			}
			else
			{
				if (args.Length != 1)
				{
					return;
				}
				k = new k0(this, Conversions.ToString(args[0]));
			}
			k.Owner = OO_00oOO.BaseMainForm;
			k.Show();
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0010411F File Offset: 0x0010231F
		public void OpenManager()
		{
			new k0(this, this.RootDir).ShowDialog();
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x00104133 File Offset: 0x00102333
		public void OpenManager(string Curdir)
		{
			new k0(this, Curdir).ShowDialog();
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x00104144 File Offset: 0x00102344
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object <<EMPTY_NAME>>(params string[] A_0)
		{
			List<string> list = new List<string>();
			if (A_0.Length == 0)
			{
				list = this.SelectFile();
			}
			else if (A_0.Length == 1)
			{
				list = this.SelectFile(A_0[0]);
			}
			object result;
			if (O0_0_O__.oO.oO_o__.())
			{
				result = list.ToArray();
			}
			else
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x00104188 File Offset: 0x00102388
		public List<string> SelectFile()
		{
			lx lx = new lx(this, "");
			List<string> result;
			if (lx.ShowDialog() == DialogResult.OK)
			{
				result = lx.OOOo.___Oo.;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x001041BC File Offset: 0x001023BC
		public List<string> SelectFile(string Curdir)
		{
			lx lx = new lx(this, Curdir);
			List<string> result;
			if (lx.ShowDialog() == DialogResult.OK)
			{
				result = lx.OOOo.___Oo.;
			}
			else
			{
				result = new List<string>();
			}
			return result;
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x001041EC File Offset: 0x001023EC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string <<EMPTY_NAME>>(params string[] A_0)
		{
			string result;
			if (A_0.Length == 0)
			{
				result = this.SelectFolder();
			}
			else if (A_0.Length == 1)
			{
				result = this.SelectFolder(A_0[0]);
			}
			return result;
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x00104218 File Offset: 0x00102418
		public string SelectFolder()
		{
			d0 d = new d0(this, "");
			string result;
			if (d.ShowDialog() == DialogResult.OK)
			{
				result = d.O.0o0oOoO.;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0010424C File Offset: 0x0010244C
		public string SelectFolder(string Curdir)
		{
			d0 d = new d0(this, Curdir);
			string result;
			if (d.ShowDialog() == DialogResult.OK)
			{
				result = d.O.0o0oOoO.;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0010427C File Offset: 0x0010247C
		public bool Connect()
		{
			bool result;
			if (this.Connected)
			{
				result = true;
			}
			else
			{
				DateTime now = DateTime.Now;
				if (this.oo_OO_.o00__.)
				{
					FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
					if (ooOOO_000._0_. != null)
					{
						ooOOO_000._0_.("正在连接服务器");
					}
				}
				try
				{
					this.O_00__Oo.oO. = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
					this.OO.oo_O_OO. = Dns.GetHostAddresses(this.OO_ooO.O.)[0];
					this.OO.oo_O_OO. = new IPEndPoint(this.OO.oo_O_OO., this.oo_Oo_.0Oo_O.);
					this.O_00__Oo.oO..Connect(this.OO.oo_O_OO.);
					this.O_00__Oo.oO..Blocking = true;
					this.O_00__Oo.oO..SendTimeout = 100000;
					this.O_00__Oo.oO..ReceiveTimeout = 10000;
				}
				catch (Exception ex)
				{
					if (this.O_00__Oo.oO. != null && this.O_00__Oo.oO..Connected)
					{
						this.O_00__Oo.oO..Close();
					}
					if (this.oo_OO_.o00__.)
					{
						FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.2 != null)
						{
							ooOOO_000._0_.2("连接服务器失败", "");
						}
					}
					return false;
				}
				this.o0__O0.o__0O_.();
				if (this.o__.0Oo. != 220)
				{
					this.Close();
					if (this.oo_OO_.o00__.)
					{
						FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.3 != null)
						{
							ooOOO_000._0_.3("连接服务器失败", this.ooooO_Oo._.);
						}
					}
					result = false;
				}
				else
				{
					if (this.oo_OO_.o00__.)
					{
						FTPClient.Oooo_000O ooOOO_000._0_.4 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.4 != null)
						{
							ooOOO_000._0_.4("传递用户名:" + this.Account);
						}
					}
					this.Oo_O.O_000.("USER " + this.oooo0O.0O0__.);
					if (this.o__.0Oo. != 331 && this.o__.0Oo. != 230)
					{
						this.o.0O0.();
						if (this.oo_OO_.o00__.)
						{
							FTPClient.OO_ ooOOO_000._0_.5 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.5 != null)
							{
								ooOOO_000._0_.5("用户名无效", this.ooooO_Oo._.);
							}
						}
						result = false;
					}
					else
					{
						if (this.oo_OO_.o00__.)
						{
							FTPClient.Oooo_000O ooOOO_000._0_.6 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.6 != null)
							{
								ooOOO_000._0_.6("传递用户密码:******");
							}
						}
						if (this.o__.0Oo. != 230)
						{
							this.Oo_O.O_000.("PASS " + this.o._o0OO__o0_., true);
							if (this.o__.0Oo. != 230 && this.o__.0Oo. != 202)
							{
								this.o.0O0.();
								if (this.oo_OO_.o00__.)
								{
									FTPClient.OO_ ooOOO_000._0_.7 = this.OoOOO_000._0_.;
									if (ooOOO_000._0_.7 != null)
									{
										ooOOO_000._0_.7("用户密码错误", this.ooooO_Oo._.);
									}
								}
								return false;
							}
						}
						this.Oo_O.O_000.("TYPE I");
						if (this.o__.0Oo. != 200)
						{
							FTPClient.OO_ ooOOO_000._0_.8 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.8 != null)
							{
								ooOOO_000._0_.8("设置二进制传输模式失败", this.ooooO_Oo._.);
							}
							result = false;
						}
						else
						{
							FTPClient.Oooo_000O ooOOO_000._0_.9 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.9 != null)
							{
								ooOOO_000._0_.9("设置二进制传输模式成功");
							}
							this.o_.0_ooO. = true;
							this.Connected = true;
							if (Operators.CompareString(this.RootDir, "", true) > 0)
							{
								this.ChangeDir(this.RootDir);
							}
							if (this.oo_OO_.o00__.)
							{
								FTPClient.Oooo_000O ooOOO_000._0_.10 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.10 != null)
								{
									ooOOO_000._0_.10("服务器连接成功,用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
								}
							}
							FTPClient.oo00_0Oo0o0 ooOOO_000._0_.11 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.11 != null)
							{
								ooOOO_000._0_.11();
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x001045D0 File Offset: 0x001027D0
		public void Close()
		{
			this.Connected = false;
			if (this.oo_OO_.o00__.)
			{
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在断开服务器");
				}
			}
			if (this.O_00__Oo.oO. != null)
			{
				this.Oo_O.O_000.("QUIT");
			}
			this.o.0O0.();
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0010461C File Offset: 0x0010281C
		public List<string> GetFileList(string path = "*.*")
		{
			List<string> list = new List<string>();
			List<string> result;
			if (!this.Connect())
			{
				result = list;
			}
			else
			{
				DateTime now = DateTime.Now;
				byte[] array = null;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在列表文件");
				}
				Socket socket = this.O_oO__0.oooOO.();
				this.Oo_O.O_000.("NLST " + path);
				if (this.o__.0Oo. != 150 && this.o__.0Oo. != 125)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("列表文件失败", this.ooooO_Oo._.);
					}
					result = list;
				}
				else
				{
					this.oO.0OOOO0oo_00. = "";
					DateTime t = DateTime.Now.AddSeconds((double)this.OOo0.o0Oooo__.);
					while (DateTime.Compare(t, DateTime.Now) > 0)
					{
						int num = socket.Receive(this.O_00__Oo.oO., this.O_00__Oo.oO..Length, SocketFlags.None);
						if (num > 0)
						{
							if (array == null)
							{
								array = new byte[num - 1 + 1];
								Array.Copy(this.O_00__Oo.oO., 0, array, 0, num);
							}
							else
							{
								int destinationIndex = array.Length;
								array = (byte[])Utils.CopyArray(array, new byte[array.Length - 1 + num + 1]);
								Array.Copy(this.O_00__Oo.oO., 0, array, destinationIndex, num);
							}
						}
						if (num <= 0)
						{
							break;
						}
					}
					if (array != null)
					{
						this.oO.0OOOO0oo_00. = this.OoO.oO..GetString(array);
					}
					string[] collection = this.oO.0OOOO0oo_00..Replace("\r", "").Split(new char[]
					{
						'\n'
					}, StringSplitOptions.RemoveEmptyEntries);
					socket.Close();
					this.o0__O0.o__0O_.();
					if (this.o__.0Oo. != 226 || Operators.CompareString(this.oO.0OOOO0oo_00., "", true) == 0)
					{
						collection = new string[0];
					}
					FTPClient.Oooo_000O ooOOO_000._0_.3 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.3 != null)
					{
						ooOOO_000._0_.3("列表文件完成,用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now) + "...");
					}
					list.AddRange(collection);
					for (int i = list.Count - 1; i >= 0; i += -1)
					{
						if (list[i].IndexOf(".") < 0)
						{
							list.RemoveAt(i);
						}
					}
					result = list;
				}
			}
			return result;
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x00104840 File Offset: 0x00102A40
		public List<string> GetDirList(string path = "")
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			list = this.GetDetailList(path);
			try
			{
				foreach (string text in list)
				{
					if (text.EndsWith("*D"))
					{
						text = text.Substring(0, text.IndexOf("*"));
						list2.Add(text);
					}
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return list2;
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x001048C4 File Offset: 0x00102AC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> GetDirectoryList(string pth = "")
		{
			return this.GetDirList(pth);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x001048D0 File Offset: 0x00102AD0
		public List<string> GetDetailList(string path = "")
		{
			List<string> list = new List<string>();
			List<string> result;
			if (!this.Connect())
			{
				result = list;
			}
			else
			{
				DateTime now = DateTime.Now;
				byte[] array = null;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在列表");
				}
				Socket socket = this.O_oO__0.oooOO.();
				if (Operators.CompareString(path, "", true) == 0)
				{
					this.Oo_O.O_000.("LIST");
				}
				else
				{
					this.Oo_O.O_000.("LIST " + path);
				}
				if (this.o__.0Oo. != 150 && this.o__.0Oo. != 125)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("列表失败", this.ooooO_Oo._.);
					}
					result = list;
				}
				else
				{
					this.oO.0OOOO0oo_00. = "";
					DateTime t = DateTime.Now.AddSeconds((double)this.OOo0.o0Oooo__.);
					while (DateTime.Compare(t, DateTime.Now) > 0)
					{
						int num = socket.Receive(this.O_00__Oo.oO., this.O_00__Oo.oO..Length, SocketFlags.None);
						if (num > 0)
						{
							if (array == null)
							{
								array = new byte[num - 1 + 1];
								Array.Copy(this.O_00__Oo.oO., 0, array, 0, num);
							}
							else
							{
								int destinationIndex = array.Length;
								array = (byte[])Utils.CopyArray(array, new byte[array.Length - 1 + num + 1]);
								Array.Copy(this.O_00__Oo.oO., 0, array, destinationIndex, num);
							}
						}
						if (num <= 0)
						{
							break;
						}
					}
					if (array != null)
					{
						this.oO.0OOOO0oo_00. = this.OoO.oO..GetString(array);
					}
					string[] array2 = this.oO.0OOOO0oo_00..Split(new char[]
					{
						'\n'
					});
					socket.Close();
					this.o0__O0.o__0O_.();
					if (this.o__.0Oo. != 226)
					{
						array2 = new string[0];
					}
					FTPClient.Oooo_000O ooOOO_000._0_.3 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.3 != null)
					{
						ooOOO_000._0_.3("列表结束,用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now) + "...");
					}
					foreach (string text in array2)
					{
						text = text.Trim(new char[]
						{
							'\n',
							'\r'
						});
						if (text.Length >= 5)
						{
							string[] array4 = text.Split(new char[]
							{
								' '
							}, StringSplitOptions.RemoveEmptyEntries);
							if (Versioned.IsNumeric(text.Substring(0, 2)))
							{
								if (array4.Length >= 4)
								{
									char c = array4[0].Substring(2, 1)[0];
									string[] array5 = array4[0].Split(new char[]
									{
										c
									});
									int num2 = Conversions.ToInteger(array5[2]);
									if (num2 <= 29)
									{
										num2 += 2000;
									}
									else if (num2 < 100)
									{
										num2 += 1900;
									}
									array4[0] = string.Concat(new string[]
									{
										array5[0],
										"/",
										array5[1],
										"/",
										Conversions.ToString(num2)
									});
									DateTime value;
									DateTime.TryParse(array4[0] + " " + array4[1], out value);
									if (array4.Length > 4)
									{
										int num3 = text.LastIndexOf(array4[2]) + array4[2].Length;
										array4[3] = text.Substring(num3 + 1).Trim();
									}
									list.Add(string.Concat(new string[]
									{
										array4[3],
										"*",
										Conversions.ToString(value),
										"*",
										Interaction.IIf(Operators.CompareString(array4[2], "<DIR>", true) == 0, "D", array4[2]).ToString()
									}));
								}
							}
							else if (array4.Length >= 8)
							{
								array4[8] = array4[8].Trim(new char[]
								{
									'\r'
								});
								if (Operators.CompareString(array4[8], ".", true) != 0 && Operators.CompareString(array4[8], "..", true) != 0)
								{
									if (array4.Length > 9)
									{
										int num4 = text.LastIndexOf(array4[7]) + array4[7].Length;
										array4[8] = text.Substring(num4 + 1).Trim();
									}
									string text2 = "";
									DateTime dateTime;
									if (!Versioned.IsNumeric(array4[7]))
									{
										text2 = " " + array4[7];
										array4[7] = DateTime.Today.Year.ToString();
										DateTime.TryParse(string.Concat(new string[]
										{
											array4[5],
											",",
											array4[6],
											",",
											array4[7],
											text2
										}), out dateTime);
										if (DateTime.Compare(dateTime, DateTime.Now) > 0)
										{
											dateTime = dateTime.AddYears(-1);
										}
									}
									else
									{
										DateTime.TryParse(string.Concat(new string[]
										{
											array4[5],
											",",
											array4[6],
											",",
											array4[7],
											text2
										}), out dateTime);
									}
									list.Add(string.Concat(new string[]
									{
										array4[8],
										"*",
										Conversions.ToString(dateTime),
										"*",
										Interaction.IIf(Operators.CompareString(array4[0].Substring(0, 1), "D", true) == 0, "D", array4[4]).ToString()
									}));
								}
							}
						}
					}
					if (this.OO.oo_O_OO..ContainsKey(this.CurrentDir))
					{
						this.OO.oo_O_OO..Remove(this.CurrentDir);
					}
					this.OO.oo_O_OO..Add(this.CurrentDir, list);
					result = list;
				}
			}
			return result;
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x00104E50 File Offset: 0x00103050
		public long GetFileSize(string fileName)
		{
			long result;
			if (!this.Connect())
			{
				result = 0L;
			}
			else
			{
				this.Oo_O.O_000.("SIZE " + fileName);
				long num = 0L;
				if (this.o__.0Oo. == 213)
				{
					num = long.Parse(this.ooooO_Oo._..Split(new char[]
					{
						' '
					})[1]);
				}
				else
				{
					FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
					if (ooOOO_000._0_. != null)
					{
						ooOOO_000._0_.("获取文件大小失败", this.ooooO_Oo._.);
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x00104ECC File Offset: 0x001030CC
		public DateTime GetFileTime(string fileName)
		{
			DateTime result;
			if (!this.Connect())
			{
				result = default(DateTime);
			}
			else
			{
				this.Oo_O.O_000.("MDTM " + fileName);
				if (this.o__.0Oo. != 213)
				{
					FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
					if (ooOOO_000._0_. != null)
					{
						ooOOO_000._0_.("获取文件时间失败", this.ooooO_Oo._.);
					}
					result = default(DateTime);
				}
				else
				{
					string text = this.ooooO_Oo._.;
					if (text.IndexOf(" ") > 0)
					{
						text = text.Substring(text.IndexOf(" ") + 1);
					}
					if (text.IndexOf(".") > 0)
					{
						text.Substring(0, text.IndexOf("."));
					}
					text = text.Trim(new char[]
					{
						'\r',
						'\n'
					});
					if (text.Length >= 14)
					{
						text = string.Concat(new string[]
						{
							text.Substring(4, 2),
							"/",
							text.Substring(6, 2),
							"/",
							text.Substring(0, 4),
							" ",
							text.Substring(8, 2),
							":",
							text.Substring(10, 2),
							":",
							text.Substring(12, 2)
						});
					}
					DateTime dateTime;
					DateTime.TryParse(text, out dateTime);
					dateTime = dateTime.AddHours((double)TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).Hours);
					result = dateTime;
				}
			}
			return result;
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x00105047 File Offset: 0x00103247
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DateTime GetFileDate(string fileName)
		{
			return this.GetFileTime(fileName);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x00105050 File Offset: 0x00103250
		internal void <<EMPTY_NAME>>()
		{
			if (this.AsyncState == o__o0_O0.Oo.00_.)
			{
				this.AsyncState = o__o0_O0.O__0_0.0__o__.;
			}
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x00105064 File Offset: 0x00103264
		public bool Download(params object[] args)
		{
			bool result;
			if (args.Length == 2)
			{
				result = this.Download(Conversions.ToString(args[0]), Conversions.ToString(args[1]), false);
			}
			else
			{
				result = (args.Length == 3 && this.Download(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2])));
			}
			return result;
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x001050BC File Offset: 0x001032BC
		public bool Download(string remFileName, string locFileName, bool ShowUI = false)
		{
			bool result;
			if (O00O0_oo_.o0_.0..Contains(remFileName.ToLower()))
			{
				MessageBox.Show("其它进程正在下载此文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				string parentPath = OO_00oOO.FileSys.GetParentPath(locFileName);
				if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
				{
					OO_00oOO.FileSys.CreateDirectory(parentPath);
				}
				if (!ShowUI)
				{
					result = this.O_oO__0.oooOO.(remFileName, locFileName, false);
				}
				else
				{
					result = (new O\u3002O\u3002(this, remFileName, locFileName).ShowDialog() == DialogResult.OK);
				}
			}
			return result;
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x0010513C File Offset: 0x0010333C
		internal void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			FTPClient.o_0oO_o0_ parameter = new FTPClient.o_0oO_o0_(A_0, A_1, A_2);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.O0o._0.));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x00105178 File Offset: 0x00103378
		private void <<EMPTY_NAME>>(object A_0)
		{
			FTPClient.o_0oO_o0_ o_0oO_o0_ = (FTPClient.o_0oO_o0_)A_0;
			this.O_oO__0.oooOO.(o_0oO_o0_.OOO0_o0.O_O., o_0oO_o0_.o0Oo0O_00O0.o., o_0oO_o0_.OOO0_o0.O_O.);
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x001051A8 File Offset: 0x001033A8
		private void UpLoadAsync1(object p)
		{
			FTPClient.Oo_oo oo_oo = (FTPClient.Oo_oo)p;
			this.o_00Oo__.o.(oo_oo.OOO0_o0.O_O., oo_oo.o0Oo0O_00O0.o., oo_oo.OOO0_o0.O_O.);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x001051D8 File Offset: 0x001033D8
		internal void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			FTPClient.Oo_oo parameter = new FTPClient.Oo_oo(A_0, A_1, A_2);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.UpLoadAsync1));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00105214 File Offset: 0x00103414
		private bool <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			bool flag;
			if (!this.Connect())
			{
				flag = false;
			}
			else
			{
				this.AsyncState = o__o0_O0.Oo.00_.;
				FileStream fileStream = null;
				Socket socket = null;
				string text = A_1 + ".fxdlif";
				bool a_ = false;
				try
				{
					if (!A_2 && OO_00oOO.FileSys.FileExists(text))
					{
						if (this.O_00__Oo.oO..Contains(A_0.ToLower()))
						{
							A_2 = true;
						}
						else
						{
							OO_00oOO.FileSys.DeleteFile(text);
						}
					}
					DateTime now = DateTime.Now;
					long fileSize = this.GetFileSize(A_0);
					long num = 0L;
					bool flag2 = false;
					if (fileSize == 0L)
					{
						this.GetFileSize(A_0);
						if (fileSize == 0L)
						{
							using (File.Create(A_1))
							{
							}
							FTPClient.o00o_O oo.oo_O_OO. = this.OO.oo_O_OO.;
							if (oo.oo_O_OO. != null)
							{
								oo.oo_O_OO.(A_0);
							}
							return true;
						}
					}
					FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
					if (ooOOO_000._0_. != null)
					{
						ooOOO_000._0_.("正在下载文件[" + OO_00oOO.FileSys.GetName(A_0) + "]...");
					}
					this.BinaryMode = true;
					if (!File.Exists(text))
					{
						fileStream = File.Create(text);
					}
					else
					{
						FileInfo fileInfo = new FileInfo(text);
						if (fileInfo.Length > fileSize && A_2)
						{
							OO_00oOO.FileSys.DeleteFile(text);
							fileStream = File.Create(text);
						}
						else
						{
							if (fileInfo.Length == fileSize && A_2)
							{
								if (OO_00oOO.FileSys.FileExists(A_1))
								{
									OO_00oOO.FileSys.DeleteFile(A_1);
								}
								OO_00oOO.FileSys.RenameFile(text, OO_00oOO.FileSys.GetName(A_1));
								FTPClient.Oooo_000O ooOOO_000._0_.2 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.2 != null)
								{
									ooOOO_000._0_.2("[" + OO_00oOO.FileSys.GetName(A_0) + "]下载完成，用时" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
								}
								FTPClient.o00o_O oo.oo_O_OO.2 = this.OO.oo_O_OO.;
								if (oo.oo_O_OO.2 != null)
								{
									oo.oo_O_OO.2(A_0);
								}
								return true;
							}
							fileStream = new FileStream(text, FileMode.Open);
						}
					}
					socket = this.O_oO__0.oooOO.();
					socket.ReceiveTimeout = 15000;
					socket.SendTimeout = 15000;
					socket.Blocking = true;
					long num2 = 0L;
					if (A_2)
					{
						num2 = fileStream.Length;
						if (num2 > 0L)
						{
							this.Oo_O.O_000.("REST " + Conversions.ToString(num2));
							if (this.o__.0Oo. != 350)
							{
								num2 = 0L;
							}
							else
							{
								fileStream.Seek(num2, SeekOrigin.Begin);
							}
						}
					}
					this.Oo_O.O_000.("RETR " + A_0);
					if (this.o__.0Oo. != 150 && this.o__.0Oo. != 125)
					{
						FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.3 != null)
						{
							ooOOO_000._0_.3("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]下载失败", this.ooooO_Oo._.);
						}
						if (this.o__.0Oo. == 550)
						{
							this.GetFileList("*.xxx");
						}
						flag = false;
					}
					else
					{
						if (!this.O_00__Oo.oO..Contains(A_0.ToLower()))
						{
							this.O_00__Oo.oO..Add(A_0.ToLower());
						}
						for (;;)
						{
							this.O0O.Ooo. = socket.Receive(this.O_00__Oo.oO., this.O_00__Oo.oO..Length, SocketFlags.None);
							fileStream.Write(this.O_00__Oo.oO., 0, this.O0O.Ooo.);
							this.OO.oo_O_OO. = DateTime.Now;
							a_ = true;
							if (this.O0O.Ooo. <= 0)
							{
								break;
							}
							num += (long)this.O0O.Ooo.;
							DateTime now2;
							if ((DateTime.Now - now2).TotalSeconds >= 0.5)
							{
								FTPClient.O0__00OO0_O oo.oo_O_OO.3 = this.OO.oo_O_OO.;
								if (oo.oo_O_OO.3 != null)
								{
									oo.oo_O_OO.3(A_0, fileSize, num2, num, DateTime.Now - now);
								}
								now2 = DateTime.Now;
							}
							if (this.OoO.oO. == o__o0_O0.O__0_0.0__o__.)
							{
								goto IL_38A;
							}
						}
						flag2 = true;
						a_ = false;
						IL_38A:
						fileStream.Close();
						if (socket.Connected)
						{
							socket.Close();
						}
						if (!flag2)
						{
							this.o0__O0.o__0O_.();
							FTPClient.Oooo_000O ooOOO_000._0_.4 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.4 != null)
							{
								ooOOO_000._0_.4("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]下载失败，用户取消...");
							}
							flag = false;
						}
						else
						{
							this.o0__O0.o__0O_.();
							if (this.o__.0Oo. != 226 && this.o__.0Oo. != 250)
							{
								FTPClient.OO_ ooOOO_000._0_.5 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.5 != null)
								{
									ooOOO_000._0_.5("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]下载失败", this.ooooO_Oo._.);
								}
								flag = false;
							}
							else
							{
								flag = true;
								if (this.O_00__Oo.oO..Contains(A_0.ToLower()))
								{
									this.O_00__Oo.oO..Remove(A_0.ToLower());
								}
								FTPClient.Oooo_000O ooOOO_000._0_.6 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.6 != null)
								{
									ooOOO_000._0_.6("[" + OO_00oOO.FileSys.GetName(A_0) + "]下载完成，用时" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
								}
								if (OO_00oOO.FileSys.FileExists(A_1))
								{
									OO_00oOO.FileSys.DeleteFile(A_1);
								}
								OO_00oOO.FileSys.RenameFile(text, OO_00oOO.FileSys.GetName(A_1));
								FTPClient.o00o_O oo.oo_O_OO.4 = this.OO.oo_O_OO.;
								if (oo.oo_O_OO.4 != null)
								{
									oo.oo_O_OO.4(A_0);
								}
								if (A_1.StartsWith(OO_00oOO.ProjectPath + "RemoteFiles\\", StringComparison.InvariantCulture))
								{
									this.Oo_O.O_000.("MDTM " + A_0);
									if (this.o__.0Oo. == 213)
									{
										string text2 = this.ooooO_Oo._.;
										if (text2.IndexOf(" ") > 0)
										{
											text2 = text2.Substring(text2.IndexOf(" ") + 1);
											text2 = text2.Trim(new char[]
											{
												'\r',
												'\n'
											});
											FileInfo fileInfo2 = new FileInfo(A_1);
											OooOOoOOo.o__o0__O_0O.0_.(A_0, text2, fileSize.ToString(), fileInfo2.LastWriteTime.Ticks.ToString());
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					if (ex is SocketException || ex is ThreadAbortException)
					{
						if (socket != null && socket.Connected)
						{
							socket.Close();
						}
						if (!this.O_00__Oo.oO..Contains(A_0.ToLower()))
						{
							this.O_00__Oo.oO..Add(A_0.ToLower());
						}
					}
					else
					{
						this.Connected = false;
					}
					FTPClient.Oooo_000O ooOOO_000._0_.7 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.7 != null)
					{
						ooOOO_000._0_.7(ex.Message);
					}
					flag = false;
				}
				finally
				{
					if (fileStream != null)
					{
						fileStream.Close();
					}
					this.AsyncState = o__o0_O0.O0oo.0.;
					if (!flag)
					{
						FTPClient.o_O000O_0oo0 oo.oo_O_OO.5 = this.OO.oo_O_OO.;
						if (oo.oo_O_OO.5 != null)
						{
							oo.oo_O_OO.5(A_0, a_);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x001058A8 File Offset: 0x00103AA8
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			FTPClient.O0OOo parameter = new FTPClient.O0OOo(A_0, A_1);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.O_oO__0.oooOO.));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x001058E0 File Offset: 0x00103AE0
		private void <<EMPTY_NAME>>(object A_0)
		{
			FTPClient.O0OOo o0OOo = (FTPClient.O0OOo)A_0;
			this.o_O0oo.O___0.(o0OOo.OOO0_o0.O_O., o0OOo.o0Oo0O_00O0.o.);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0010590C File Offset: 0x00103B0C
		internal bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				this.AsyncState = o__o0_O0.Oo.00_.;
				if (this.ooo0000.OOO0. == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.ooo0000.OOO0., new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.ooo0000.OOO0., ref flag);
					if (this.ooo0000.OOO0..State == 0)
					{
						this.ooo0000.OOO0..State = 2;
						this.ooo0000.OOO0. = null;
					}
					else if (this.ooo0000.OOO0..State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.ooo0000.OOO0..State = 1;
					if (flag)
					{
						Monitor.Exit(this.ooo0000.OOO0.);
					}
				}
				DataTable dataTable = new DataTable();
				FileInfo fileInfo = new FileInfo(A_1);
				if (Operators.CompareString(this.o__00OO_o.0_O., OO_00oOO.ProjectFile, true) != 0 || this.ooo0000.OOO0. == null)
				{
					this.o__00OO_o.0_O. = OO_00oOO.ProjectFile;
					string text = OO_00oOO.ProjectPath + "RemoteFiles\\_foxdownloadinfo.mdb";
					if (!OO_00oOO.FileSys.FileExists(text))
					{
						FTPClient.oOOooO__0_00 oo.oo_O_OO. = this.OO.oo_O_OO.;
						if (oo.oo_O_OO. != null)
						{
							oo.oo_O_OO.(A_0, A_1, false);
						}
						return false;
					}
					this.ooo0000.OOO0. = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
					this.ooo0000.OOO0. = new OleDbDataAdapter("", this.ooo0000.OOO0.);
				}
				this.ooo0000.OOO0..SelectCommand.CommandText = "Select * From [Files] Where [remfile] = '" + A_0 + "'";
				this.ooo0000.OOO0..Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					FTPClient.oOOooO__0_00 oo.oo_O_OO.2 = this.OO.oo_O_OO.;
					if (oo.oo_O_OO.2 != null)
					{
						oo.oo_O_OO.2(A_0, A_1, false);
					}
					return false;
				}
				DataRow dataRow = dataTable.Rows[0];
				string text2 = "";
				string right = this.GetFileSize(A_0).ToString();
				this.Oo_O.O_000.("MDTM " + A_0);
				if (this.o__.0Oo. == 213)
				{
					text2 = this.ooooO_Oo._.;
					if (text2.IndexOf(" ") > 0)
					{
						text2 = text2.Substring(text2.IndexOf(" ") + 1);
						text2 = text2.Trim(new char[]
						{
							'\r',
							'\n'
						});
					}
				}
				if (Operators.CompareString(dataRow["remtime"].ToString(), text2, true) == 0 && Operators.CompareString(dataRow["remsize"].ToString(), right, true) == 0 && Operators.CompareString(fileInfo.Length.ToString(), right, true) == 0 && Operators.CompareString(dataRow["loctime"].ToString(), fileInfo.LastWriteTime.Ticks.ToString(), true) == 0)
				{
					FTPClient.oOOooO__0_00 oo.oo_O_OO.3 = this.OO.oo_O_OO.;
					if (oo.oo_O_OO.3 != null)
					{
						oo.oo_O_OO.3(A_0, A_1, true);
					}
					return true;
				}
			}
			catch (Exception ex)
			{
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.(ex.Message);
				}
			}
			finally
			{
				this.AsyncState = o__o0_O0.O0oo.0.;
			}
			FTPClient.oOOooO__0_00 oo.oo_O_OO.4 = this.OO.oo_O_OO.;
			if (oo.oo_O_OO.4 != null)
			{
				oo.oo_O_OO.4(A_0, A_1, false);
			}
			return false;
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x00105C48 File Offset: 0x00103E48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Upload(params object[] args)
		{
			bool result;
			if (args.Length == 1)
			{
				result = this.Upload(Conversions.ToString(args[0]));
			}
			else if (args.Length == 2)
			{
				result = this.Upload(Conversions.ToString(args[0]), Conversions.ToString(args[1]), false);
			}
			else
			{
				result = (args.Length == 3 && this.Upload(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2])));
			}
			return result;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x00105CB6 File Offset: 0x00103EB6
		public bool Upload(string locfileName)
		{
			return this.ooo0000.OOO0.(locfileName, false);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x00105CC0 File Offset: 0x00103EC0
		public bool Upload(string locfileName, string remFileName, bool ShowUI = false)
		{
			bool result;
			if (!ShowUI)
			{
				result = this.o_00Oo__.o.(locfileName, remFileName, false);
			}
			else
			{
				result = (new O\u3000\u3000\u3002\u3002\u3002\u3002\u3002\u3002_(this, locfileName, remFileName).ShowDialog() == DialogResult.OK);
			}
			return result;
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x00105CF4 File Offset: 0x00103EF4
		internal bool <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			string a_ = this.CurrentDir.TrimEnd(new char[]
			{
				'/'
			}) + "/" + OO_00oOO.FileSys.GetName(A_0);
			return this.o_00Oo__.o.(A_0, a_, A_1);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00105D38 File Offset: 0x00103F38
		internal bool <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			bool flag;
			if (!this.Connect())
			{
				flag = false;
			}
			else if (OO_00oOO.FileIsOpened(A_0))
			{
				MessageBox.Show("文件已经被打开，无法上传！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				flag = false;
			}
			else
			{
				this.AsyncState = o__o0_O0.Oo.00_.;
				FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
				Socket socket = null;
				try
				{
					long num = 0L;
					long num2 = 0L;
					if (A_2)
					{
						try
						{
							this.BinaryMode = true;
							if (this.FileExists(A_1))
							{
								num = this.GetFileSize(A_1);
							}
						}
						catch (Exception ex)
						{
							num = 0L;
						}
					}
					if (A_2 && fileStream.Length < num)
					{
						num = 0L;
					}
					else if (A_2 && fileStream.Length == num)
					{
						fileStream.Close();
						return false;
					}
					DateTime now = DateTime.Now;
					FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
					if (ooOOO_000._0_. != null)
					{
						ooOOO_000._0_.("正在上传文件[" + OO_00oOO.FileSys.GetName(A_0) + "]");
					}
					socket = this.O_oO__0.oooOO.();
					socket.ReceiveTimeout = 15000;
					socket.SendTimeout = 15000;
					socket.Blocking = true;
					if (num > 0L)
					{
						this.Oo_O.O_000.("REST " + Conversions.ToString(num));
						if (this.o__.0Oo. != 350)
						{
							num = 0L;
						}
					}
					this.Oo_O.O_000.("STOR " + A_1);
					if (this.o__.0Oo. != 125 && this.o__.0Oo. != 150)
					{
						FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.2 != null)
						{
							ooOOO_000._0_.2("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]上传失败", this.ooooO_Oo._.);
						}
						if (this.o__.0Oo. == 550)
						{
							this.GetFileList("*.xxx");
						}
						flag = false;
					}
					else
					{
						if (num != 0L)
						{
							fileStream.Seek(num, SeekOrigin.Begin);
						}
						this.O0O.Ooo. = fileStream.Read(this.O00_O.O__o., 0, this.O00_O.O__o..Length);
						while (this.O0O.Ooo. > 0)
						{
							socket.Send(this.O00_O.O__o., this.O0O.Ooo., SocketFlags.None);
							this.O0O.Ooo. = fileStream.Read(this.O00_O.O__o., 0, this.O00_O.O__o..Length);
							this.OO.oo_O_OO. = DateTime.Now;
							if (this.OoO.oO. == o__o0_O0.O__0_0.0__o__.)
							{
								break;
							}
							num2 += (long)this.O0O.Ooo.;
							DateTime now2;
							if ((DateTime.Now - now2).TotalSeconds >= 0.5)
							{
								FTPClient.O_00O_OOo00 ooo0_o0.O_O. = this.OOO0_o0.O_O.;
								if (ooo0_o0.O_O. != null)
								{
									ooo0_o0.O_O.(A_0, fileStream.Length, num, num2, DateTime.Now - now);
								}
								now2 = DateTime.Now;
							}
						}
						fileStream.Close();
						if (socket.Connected)
						{
							socket.Close();
						}
						if (this.AsyncState == o__o0_O0.O__0_0.0__o__.)
						{
							this.o0__O0.o__0O_.();
							FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.3 != null)
							{
								ooOOO_000._0_.3("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]上传失败，用户取消...", this.ooooO_Oo._.);
							}
							flag = false;
						}
						else
						{
							this.o0__O0.o__0O_.();
							if (this.o__.0Oo. != 226 && this.o__.0Oo. != 250)
							{
								FTPClient.OO_ ooOOO_000._0_.4 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.4 != null)
								{
									ooOOO_000._0_.4("文件[" + OO_00oOO.FileSys.GetName(A_0) + "]上传失败", this.ooooO_Oo._.);
								}
								flag = false;
							}
							else
							{
								FTPClient.Oooo_000O ooOOO_000._0_.5 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.5 != null)
								{
									ooOOO_000._0_.5(OO_00oOO.FileSys.GetName(A_0) + " 上传完成，用时" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
								}
								FTPClient.Oo_O0_0 ooOOO_000._0_.6 = this.OoOOO_000._0_.;
								if (ooOOO_000._0_.6 != null)
								{
									ooOOO_000._0_.6(A_0, A_1);
								}
								flag = true;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					if ((ex2 is SocketException || ex2 is ThreadAbortException) && socket != null && socket.Connected)
					{
						socket.Close();
					}
					FTPClient.Oooo_000O ooOOO_000._0_.7 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.7 != null)
					{
						ooOOO_000._0_.7(ex2.Message);
					}
					flag = false;
				}
				finally
				{
					if (fileStream != null)
					{
						fileStream.Close();
					}
					if (!flag)
					{
						FTPClient.oo00Oo_ ooOOO_000._0_.8 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.8 != null)
						{
							ooOOO_000._0_.8(A_0);
						}
					}
					this.AsyncState = o__o0_O0.O0oo.0.;
				}
			}
			return flag;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x0010618C File Offset: 0x0010438C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void UploadDirectory(params object[] args)
		{
			if (args.Length == 2)
			{
				this.UploadDirectory(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]));
				return;
			}
			if (args.Length == 3)
			{
				this.UploadDirectory(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]), Conversions.ToString(args[2]));
			}
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x001061DA File Offset: 0x001043DA
		public void UploadDirectory(string path, bool recurse)
		{
			this.UploadDirectory(path, recurse, "*.*");
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x001061EC File Offset: 0x001043EC
		public void UploadDirectory(string path, bool recurse, string mask)
		{
			string[] array = path.Replace("/", "\\").Split(new char[]
			{
				'\\'
			});
			string dirName = array[array.Length - 1];
			if (!this.DirExists(dirName))
			{
				this.MakeDir(dirName);
			}
			this.ChangeDir(dirName);
			foreach (string a_ in Directory.GetFiles(path, mask))
			{
				this.ooo0000.OOO0.(a_, true);
			}
			if (recurse)
			{
				foreach (string path2 in Directory.GetDirectories(path))
				{
					this.UploadDirectory(path2, recurse, mask);
				}
			}
			this.ChangeDir("..");
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x00106295 File Offset: 0x00104495
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Delete(string fileName)
		{
			return this.DeleteFile(fileName);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x001062A0 File Offset: 0x001044A0
		public bool DeleteFile(string fileName)
		{
			bool result;
			if (!this.Connect())
			{
				result = false;
			}
			else
			{
				DateTime now = DateTime.Now;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在删除文件[" + fileName + "]");
				}
				this.Oo_O.O_000.("DELE " + fileName);
				if (this.o__.0Oo. != 250)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("删除文件失败", this.ooooO_Oo._.);
					}
					result = false;
				}
				else
				{
					FTPClient.Oooo_000O ooOOO_000._0_.3 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.3 != null)
					{
						ooOOO_000._0_.3("成功删除文件[" + fileName + "],用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x00106358 File Offset: 0x00104558
		public bool Rename(string oldFileName, string newFileName)
		{
			bool result;
			if (!this.Connect())
			{
				result = false;
			}
			else
			{
				DateTime now = DateTime.Now;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在重命名[" + oldFileName + "]");
				}
				this.Oo_O.O_000.("RNFR " + oldFileName);
				if (this.o__.0Oo. != 350)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("重命名[" + oldFileName + "]失败", this.ooooO_Oo._.);
					}
					result = false;
				}
				else
				{
					this.Oo_O.O_000.("RNTO " + newFileName);
					if (this.o__.0Oo. != 250)
					{
						FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.3 != null)
						{
							ooOOO_000._0_.3("重命名[" + oldFileName + "]失败", this.ooooO_Oo._.);
						}
						result = false;
					}
					else
					{
						FTPClient.Oooo_000O ooOOO_000._0_.4 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.4 != null)
						{
							ooOOO_000._0_.4(string.Concat(new string[]
							{
								"[",
								oldFileName,
								"]已经重命名至[",
								newFileName,
								"] ,用时:",
								O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now)
							}));
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00106484 File Offset: 0x00104684
		public bool FileExists(string FileName)
		{
			return this.GetFileList(FileName).Count > 0;
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x001064A8 File Offset: 0x001046A8
		public bool DirExists(string dirName)
		{
			string currentDir = this.CurrentDir;
			bool result;
			if (Operators.CompareString(currentDir, dirName, true) == 0)
			{
				result = true;
			}
			else
			{
				this.ChangeDir(dirName);
				if (Operators.CompareString(this.CurrentDir, currentDir, true) != 0)
				{
					this.ChangeDir(currentDir);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x001064F0 File Offset: 0x001046F0
		public bool MakeDir(string dirName)
		{
			bool result;
			if (!this.Connect())
			{
				result = false;
			}
			else
			{
				DateTime now = DateTime.Now;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在创建目录[" + dirName + "]");
				}
				this.Oo_O.O_000.("MKD " + dirName);
				if (this.o__.0Oo. != 250 && this.o__.0Oo. != 257)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("创建目录[" + dirName + "]失败", this.ooooO_Oo._.);
					}
					result = false;
				}
				else
				{
					FTPClient.Oooo_000O ooOOO_000._0_.3 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.3 != null)
					{
						ooOOO_000._0_.3("成功创建目录[" + dirName + "],用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x001065C0 File Offset: 0x001047C0
		private bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (!this.Connect())
			{
				result = false;
			}
			else
			{
				DateTime now = DateTime.Now;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在删除目录[" + A_0 + "]");
				}
				this.Oo_O.O_000.("RMD " + A_0);
				if (this.o__.0Oo. != 250)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("[" + A_0 + "]删除失败", this.ooooO_Oo._.);
					}
					result = false;
				}
				else
				{
					FTPClient.Oooo_000O ooOOO_000._0_.3 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.3 != null)
					{
						ooOOO_000._0_.3("成功删除目录[" + A_0 + "],用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x00106680 File Offset: 0x00104880
		// (set) Token: 0x06002690 RID: 9872 RVA: 0x00106688 File Offset: 0x00104888
		public string FTPName
		{
			get
			{
				return this.oo0O_.O_000o.;
			}
			set
			{
				this.oo0O_.O_000o. = value;
			}
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x00106694 File Offset: 0x00104894
		private bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (!this.Connect())
			{
				result = false;
			}
			else
			{
				this.ChangeDir(A_0);
				List<string> detailList = this.GetDetailList("");
				try
				{
					foreach (string text in detailList)
					{
						if (text.EndsWith("*D"))
						{
							if (!this.Oo_O.O_000.(text.Substring(0, text.IndexOf("*"))))
							{
								break;
							}
						}
						else if (!this.DeleteFile(text.Substring(0, text.IndexOf("*"))))
						{
							break;
						}
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.ChangeDir("..");
				result = this.o___o0_O00._0.(A_0);
			}
			return result;
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00106758 File Offset: 0x00104958
		public bool DeleteDir(string dirName, bool anyway = false)
		{
			bool result;
			if (!this.DirExists(dirName))
			{
				result = false;
			}
			else if (anyway)
			{
				result = this.Oo_O.O_000.(dirName);
			}
			else
			{
				result = this.o___o0_O00._0.(dirName);
			}
			return result;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x00106788 File Offset: 0x00104988
		public void ChangeDir(string dirName)
		{
			if (Operators.CompareString(dirName, null, true) != 0 && !dirName.Equals(".") && dirName.Length != 0 && this.Connect())
			{
				DateTime now = DateTime.Now;
				FTPClient.Oooo_000O ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("正在进入目录[" + dirName + "]");
				}
				this.Oo_O.O_000.("CWD " + dirName);
				if (this.o__.0Oo. != 250)
				{
					FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.2 != null)
					{
						ooOOO_000._0_.2("[" + dirName + "]进入失败", this.ooooO_Oo._.);
						return;
					}
				}
				else
				{
					this.Oo_O.O_000.("PWD");
					if (this.o__.0Oo. != 257)
					{
						FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.3 != null)
						{
							ooOOO_000._0_.3("[" + dirName + "]进入失败", this.ooooO_Oo._.);
							return;
						}
					}
					else
					{
						this.o_.0_ooO. = this.oO.0OOOO0oo_00..Split(new char[]
						{
							'"'
						})[1];
						FTPClient.Oooo_000O ooOOO_000._0_.4 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.4 != null)
						{
							ooOOO_000._0_.4("已经进入目录[" + this.o_.0_ooO. + "],用时:" + O00O0_oo_.OOoo0_00.O0o_O.(DateTime.Now - now));
						}
					}
				}
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x001068CC File Offset: 0x00104ACC
		public string CurrentDir
		{
			get
			{
				if (Operators.CompareString(this.o_.0_ooO., "", true) == 0)
				{
					if (!this.Connect())
					{
						return "";
					}
					this.Oo_O.O_000.("PWD");
					if (this.o__.0Oo. != 257)
					{
						FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
						if (ooOOO_000._0_. != null)
						{
							ooOOO_000._0_.("获取当前目录失败！", this.ooooO_Oo._.);
						}
						return "/";
					}
					this.o_.0_ooO. = this.oO.0OOOO0oo_00..Split(new char[]
					{
						'"'
					})[1];
				}
				return this.o_.0_ooO.;
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x00106960 File Offset: 0x00104B60
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			if (A_0.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries).Length > 0)
			{
				A_0 = A_0.Substring(0, A_0.LastIndexOf("/") + 1);
				if (Operators.CompareString(this.RootDir, "", true) > 0 && A_0.Length < this.RootDir.Length && this.RootDir.StartsWith(A_0))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x001069D8 File Offset: 0x00104BD8
		private void <<EMPTY_NAME>>()
		{
			this.oO.0OOOO0oo_00. = "";
			this.ooooO_Oo._. = this.o_.O0O___O.();
			if (this.ooooO_Oo._..Length > 3)
			{
				this.o__.0Oo. = int.Parse(this.ooooO_Oo._..Substring(0, 3));
				return;
			}
			this.ooooO_Oo._. = null;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x00106A2C File Offset: 0x00104C2C
		private string <<EMPTY_NAME>>()
		{
			string result;
			try
			{
				byte[] array = null;
				do
				{
					this.O0O.Ooo. = this.O_00__Oo.oO..Receive(this.O_00__Oo.oO., this.O_00__Oo.oO..Length, SocketFlags.None);
					if (this.O0O.Ooo. > 0)
					{
						if (array == null)
						{
							array = new byte[this.O0O.Ooo. - 1 + 1];
							Array.Copy(this.O_00__Oo.oO., 0, array, 0, this.O0O.Ooo.);
						}
						else
						{
							int destinationIndex = array.Length;
							array = (byte[])Utils.CopyArray(array, new byte[array.Length - 1 + this.O0O.Ooo. + 1]);
							Array.Copy(this.O_00__Oo.oO., 0, array, destinationIndex, this.O0O.Ooo.);
						}
					}
				}
				while (this.O0O.Ooo. >= this.O_00__Oo.oO..Length);
				if (array != null)
				{
					this.oO.0OOOO0oo_00. = this.OoO.oO..GetString(array);
				}
				string[] array2 = this.oO.0OOOO0oo_00..Split(new char[]
				{
					'\n'
				});
				if (this.oO.0OOOO0oo_00..Length > 2)
				{
					this.oO.0OOOO0oo_00. = array2[array2.Length - 2];
				}
				else
				{
					this.oO.0OOOO0oo_00. = array2[0];
				}
				int num;
				if (this.oO.0OOOO0oo_00..Length > 4 && !this.oO.0OOOO0oo_00..Substring(3, 1).Equals(" "))
				{
					result = this.o_.O0O___O.();
				}
				else if (this.oO.0OOOO0oo_00..Length > 4 && !int.TryParse(this.oO.0OOOO0oo_00..Substring(0, 3), out num))
				{
					result = this.o_.O0O___O.();
				}
				else
				{
					result = this.oO.0OOOO0oo_00.;
				}
			}
			catch (Exception ex)
			{
				FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("FTP错误", ex.ToString());
				}
				this.Connected = false;
				result = "";
			}
			return result;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x00106BEC File Offset: 0x00104DEC
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_O.O_000.(A_0, false);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x00106BF8 File Offset: 0x00104DF8
		private void <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			try
			{
				byte[] bytes = this.OoO.oO..GetBytes((A_0 + "\r\n").ToCharArray());
				this.O_00__Oo.oO..Send(bytes, bytes.Length, SocketFlags.None);
				if (A_1)
				{
					Thread.Sleep(100);
				}
				this.o0__O0.o__0O_.();
				this.OO.oo_O_OO. = DateTime.Now;
			}
			catch (Exception ex)
			{
				FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("FTP错误", ex.ToString());
				}
				this.Connected = false;
			}
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x00106C90 File Offset: 0x00104E90
		private Socket <<EMPTY_NAME>>()
		{
			this.Oo_O.O_000.("PASV");
			Socket result;
			if (this.o__.0Oo. != 227)
			{
				FTPClient.OO_ ooOOO_000._0_. = this.OoOOO_000._0_.;
				if (ooOOO_000._0_. != null)
				{
					ooOOO_000._0_.("进入PASV模式失败", this.ooooO_Oo._.);
				}
				result = null;
			}
			else
			{
				int num = this.ooooO_Oo._..IndexOf('(');
				int num2 = this.ooooO_Oo._..IndexOf(')');
				string text = this.ooooO_Oo._..Substring(num + 1, num2 - num - 1);
				int[] array = new int[7];
				int length = text.Length;
				int num3 = 0;
				string text2 = "";
				int num4 = 0;
				while (num4 < length && num3 <= 6)
				{
					char c = char.Parse(text.Substring(num4, 1));
					if (char.IsDigit(c))
					{
						text2 += Conversions.ToString(c);
					}
					else if (c != ',')
					{
						FTPClient.OO_ ooOOO_000._0_.2 = this.OoOOO_000._0_.;
						if (ooOOO_000._0_.2 != null)
						{
							ooOOO_000._0_.2("PASV 格式不正确", this.ooooO_Oo._.);
						}
						return null;
					}
					if (c == ',' || num4 + 1 == length)
					{
						try
						{
							array[num3] = int.Parse(text2);
							num3++;
							text2 = "";
						}
						catch (Exception ex)
						{
							FTPClient.OO_ ooOOO_000._0_.3 = this.OoOOO_000._0_.;
							if (ooOOO_000._0_.3 != null)
							{
								ooOOO_000._0_.3("PASV 格式不正确(不支持吗?)", this.ooooO_Oo._.);
							}
							return null;
						}
					}
					num4++;
				}
				string.Concat(new string[]
				{
					Conversions.ToString(array[0]),
					".",
					Conversions.ToString(array[1]),
					".",
					Conversions.ToString(array[2]),
					".",
					Conversions.ToString(array[3])
				});
				int port = (array[4] << 8) + array[5];
				Socket socket = null;
				try
				{
					socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
					IPEndPoint remoteEP = new IPEndPoint(this.OO.oo_O_OO., port);
					socket.Connect(remoteEP);
				}
				catch (Exception ex2)
				{
					if (socket == null && socket.Connected)
					{
						socket.Close();
					}
					FTPClient.OO_ ooOOO_000._0_.4 = this.OoOOO_000._0_.;
					if (ooOOO_000._0_.4 != null)
					{
						ooOOO_000._0_.4("不能连接到服务器", ex2.Message);
					}
					return null;
				}
				result = socket;
			}
			return result;
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x00106EE4 File Offset: 0x001050E4
		private void <<EMPTY_NAME>>()
		{
			if (this.O_00__Oo.oO. != null)
			{
				this.O_00__Oo.oO..Close();
				this.O_00__Oo.oO. = null;
			}
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x00106F00 File Offset: 0x00105100
		private void <<EMPTY_NAME>>(object A_0, ElapsedEventArgs A_1)
		{
			if (this.Connected && this.AsyncState == o__o0_O0.O0oo.0. && (DateTime.Now - this.OO.oo_O_OO.).TotalSeconds > 30.0)
			{
				this.OO.oo_O_OO. = DateTime.Now;
				new Thread(new ThreadStart(this.O_oO__0.oooOO.)).Start();
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x00106F64 File Offset: 0x00105164
		private void <<EMPTY_NAME>>()
		{
			try
			{
				this.Oo_O.O_000.("PWD");
				if (this.o__.0Oo. != 257)
				{
					this.Connected = false;
				}
				else
				{
					this.o_.0_ooO. = this.oO.0OOOO0oo_00..Split(new char[]
					{
						'"'
					})[1];
				}
			}
			catch (Exception ex)
			{
				this.Connected = false;
			}
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x00106FD8 File Offset: 0x001051D8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.oO0O._0OOO0_O. = true;
			this.Connected = false;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x00106FE8 File Offset: 0x001051E8
		public static bool Ping()
		{
			FTPClient.a a = new FTPClient.a();
			return a.b() && a.a() && a.c();
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x00107014 File Offset: 0x00105214
		internal FTPClient <<EMPTY_NAME>>()
		{
			return new FTPClient
			{
				Host = this.Host,
				Account = this.Account,
				Password = this.Password,
				Port = this.Port,
				UTF8 = this.UTF8,
				RootDir = this.RootDir,
				UploadEnabled = this.UploadEnabled,
				DownloadEnabled = this.DownloadEnabled,
				RenameEnabled = this.RenameEnabled,
				DeleteEnabled = this.DeleteEnabled,
				MakerDirEnabled = this.MakerDirEnabled,
				OpenFileEnabled = this.OpenFileEnabled,
				FTPName = this.FTPName
			};
		}

		// Token: 0x04000FC1 RID: 4033
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FC2 RID: 4034
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FC3 RID: 4035
		private Encoding <<EMPTY_NAME>>;

		// Token: 0x04000FC4 RID: 4036
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FC5 RID: 4037
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FC6 RID: 4038
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FC7 RID: 4039
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FC8 RID: 4040
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FC9 RID: 4041
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FCA RID: 4042
		private IPAddress <<EMPTY_NAME>>;

		// Token: 0x04000FCB RID: 4043
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04000FCC RID: 4044
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FCD RID: 4045
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FCE RID: 4046
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FCF RID: 4047
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FD0 RID: 4048
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FD1 RID: 4049
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FD2 RID: 4050
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FD3 RID: 4051
		private byte[] <<EMPTY_NAME>>;

		// Token: 0x04000FD4 RID: 4052
		private byte[] <<EMPTY_NAME>>;

		// Token: 0x04000FD5 RID: 4053
		private Socket <<EMPTY_NAME>>;

		// Token: 0x04000FD6 RID: 4054
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FD7 RID: 4055
		private o__o0_O0 <<EMPTY_NAME>>;

		// Token: 0x04000FD8 RID: 4056
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FD9 RID: 4057
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FDA RID: 4058
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FDB RID: 4059
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FDC RID: 4060
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FDD RID: 4061
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FDE RID: 4062
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FDF RID: 4063
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FE0 RID: 4064
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FE1 RID: 4065
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FE2 RID: 4066
		[CompilerGenerated]
		private FTPClient.O0__00OO0_O <<EMPTY_NAME>>;

		// Token: 0x04000FE3 RID: 4067
		[CompilerGenerated]
		private FTPClient.o00o_O <<EMPTY_NAME>>;

		// Token: 0x04000FE4 RID: 4068
		[CompilerGenerated]
		private FTPClient.o_O000O_0oo0 <<EMPTY_NAME>>;

		// Token: 0x04000FE5 RID: 4069
		[CompilerGenerated]
		private FTPClient.O_00O_OOo00 <<EMPTY_NAME>>;

		// Token: 0x04000FE6 RID: 4070
		[CompilerGenerated]
		private FTPClient.Oo_O0_0 <<EMPTY_NAME>>;

		// Token: 0x04000FE7 RID: 4071
		[CompilerGenerated]
		private FTPClient.oo00Oo_ <<EMPTY_NAME>>;

		// Token: 0x04000FE8 RID: 4072
		[CompilerGenerated]
		private FTPClient.oo00_0Oo0o0 <<EMPTY_NAME>>;

		// Token: 0x04000FE9 RID: 4073
		[CompilerGenerated]
		private FTPClient.Oooo_000O <<EMPTY_NAME>>;

		// Token: 0x04000FEA RID: 4074
		[CompilerGenerated]
		private FTPClient.OO_ <<EMPTY_NAME>>;

		// Token: 0x04000FEB RID: 4075
		[CompilerGenerated]
		private FTPClient.oOOooO__0_00 <<EMPTY_NAME>>;

		// Token: 0x04000FEC RID: 4076
		[AccessedThroughProperty("Timer")]
		[CompilerGenerated]
		private System.Timers.Timer <<EMPTY_NAME>>;

		// Token: 0x04000FED RID: 4077
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000FEE RID: 4078
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000FEF RID: 4079
		internal Dictionary<string, List<string>> <<EMPTY_NAME>>;

		// Token: 0x04000FF0 RID: 4080
		private Thread <<EMPTY_NAME>>;

		// Token: 0x04000FF1 RID: 4081
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04000FF2 RID: 4082
		[CompilerGenerated]
		[AccessedThroughProperty("MainForm")]
		private Form <<EMPTY_NAME>>;

		// Token: 0x04000FF3 RID: 4083
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000FF4 RID: 4084
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FF5 RID: 4085
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x04000FF6 RID: 4086
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000FF7 RID: 4087
		private StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x020002CC RID: 716
		[EditorBrowsable(EditorBrowsableState.Never)]
		public class oO_000_OOo_o : Exception
		{
			// Token: 0x060026A1 RID: 9889 RVA: 0x001070C2 File Offset: 0x001052C2
			public oO_000_OOo_o(string A_0) : base(A_0)
			{
			}

			// Token: 0x060026A2 RID: 9890 RVA: 0x001070CB File Offset: 0x001052CB
			public oO_000_OOo_o(string A_0, Exception A_1) : base(A_0, A_1)
			{
			}
		}

		// Token: 0x020002CD RID: 717
		// (Invoke) Token: 0x060026A6 RID: 9894
		internal delegate void O0__00OO0_O(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4);

		// Token: 0x020002CE RID: 718
		// (Invoke) Token: 0x060026AA RID: 9898
		internal delegate void o00o_O(string A_0);

		// Token: 0x020002CF RID: 719
		// (Invoke) Token: 0x060026AE RID: 9902
		internal delegate void o_O000O_0oo0(string A_0, bool A_1);

		// Token: 0x020002D0 RID: 720
		// (Invoke) Token: 0x060026B2 RID: 9906
		internal delegate void O_00O_OOo00(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4);

		// Token: 0x020002D1 RID: 721
		// (Invoke) Token: 0x060026B6 RID: 9910
		internal delegate void Oo_O0_0(string A_0, string A_1);

		// Token: 0x020002D2 RID: 722
		// (Invoke) Token: 0x060026BA RID: 9914
		internal delegate void oo00Oo_(string A_0);

		// Token: 0x020002D3 RID: 723
		// (Invoke) Token: 0x060026BE RID: 9918
		internal delegate void oo00_0Oo0o0();

		// Token: 0x020002D4 RID: 724
		// (Invoke) Token: 0x060026C2 RID: 9922
		internal delegate void Oooo_000O(string A_0);

		// Token: 0x020002D5 RID: 725
		// (Invoke) Token: 0x060026C6 RID: 9926
		internal delegate void OO_(string A_0, string A_1);

		// Token: 0x020002D6 RID: 726
		// (Invoke) Token: 0x060026CA RID: 9930
		internal delegate void oOOooO__0_00(string A_0, string A_1, bool A_2);

		// Token: 0x020002D7 RID: 727
		private class o_0oO_o0_
		{
			// Token: 0x060026CB RID: 9931 RVA: 0x001070D5 File Offset: 0x001052D5
			internal o_0oO_o0_(string A_0, string A_1, bool A_2)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
				this.OOO0_o0.O_O. = A_2;
			}

			// Token: 0x04000FF8 RID: 4088
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000FF9 RID: 4089
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000FFA RID: 4090
			internal bool <<EMPTY_NAME>>;
		}

		// Token: 0x020002D8 RID: 728
		private class Oo_oo
		{
			// Token: 0x060026CC RID: 9932 RVA: 0x001070F2 File Offset: 0x001052F2
			internal Oo_oo(string A_0, string A_1, bool A_2)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
				this.OOO0_o0.O_O. = A_2;
			}

			// Token: 0x04000FFB RID: 4091
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000FFC RID: 4092
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000FFD RID: 4093
			internal bool <<EMPTY_NAME>>;
		}

		// Token: 0x020002D9 RID: 729
		private class O0OOo
		{
			// Token: 0x060026CD RID: 9933 RVA: 0x0010710F File Offset: 0x0010530F
			internal O0OOo(string A_0, string A_1)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
			}

			// Token: 0x04000FFE RID: 4094
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000FFF RID: 4095
			internal string <<EMPTY_NAME>>;
		}

		// Token: 0x020002DA RID: 730
		private class a
		{
			// Token: 0x060026CE RID: 9934 RVA: 0x00107128 File Offset: 0x00105328
			internal a()
			{
				this.a = 4;
				this.c = 100;
				this.d = 41917;
				this.e = 9900;
				this.e = "Project";
				this.f = "Identify";
				this.g = "";
				this.h = O00O0_oo_.O.oO__o.();
				this.i = "EUNumber";
				this.k = "fox";
				this.l = "table";
				this.m = "eKaQbTBxmrBHzMuF2nlPkw";
				this.n = "==";
				this.a();
				this.e += this.c;
			}

			// Token: 0x060026CF RID: 9935 RVA: 0x001071DC File Offset: 0x001053DC
			internal bool b()
			{
				int num;
				bool result;
				int num4;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					if (Operators.CompareString(this.a, "", true) != 0 && Operators.CompareString(this.b, "", true) != 0)
					{
						goto IL_38;
					}
					IL_2F:
					num2 = 3;
					result = false;
					goto IL_BE;
					IL_38:
					num2 = 4;
					this.c = this.b.Substring(0, this.a);
					IL_52:
					num2 = 5;
					this.d = this.a.Substring(0, this.a);
					IL_6C:
					num2 = 6;
					int.TryParse(this.c, out this.b);
					IL_80:
					num2 = 7;
					int.TryParse(this.d, out this.f);
					IL_94:
					num2 = 8;
					result = (this.f == (this.b + this.d * this.a * 4 + 1) % this.e);
					IL_BE:
					goto IL_131;
					IL_C0:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_F2:
					goto IL_126;
					IL_F4:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_104:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_F4;
				}
				IL_126:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_131:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x060026D0 RID: 9936 RVA: 0x00107340 File Offset: 0x00105540
			internal bool a()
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
					this.g = "";
					IL_14:
					num2 = 3;
					if (Operators.CompareString(this.a, "", true) != 0 && Operators.CompareString(this.b, "", true) != 0)
					{
						goto IL_45;
					}
					IL_3C:
					num2 = 4;
					result = false;
					goto IL_FE;
					IL_45:
					num2 = 5;
					this.d = this.a.Substring(this.a, this.a);
					IL_64:
					num2 = 6;
					this.c = O00O0_oo_.O__o00o0.Ooo..hidprop2;
					IL_76:
					num2 = 7;
					int num3 = this.a - 1;
					for (int i = 0; i <= num3; i++)
					{
						IL_87:
						num2 = 8;
						this.g += Conversions.ToString((int)((this.c[i] + '\u0001') % '\t' + '\u0001'));
						IL_B3:
						num2 = 9;
					}
					IL_C2:
					num2 = 10;
					int.TryParse(this.g, out this.b);
					IL_D7:
					num2 = 11;
					int.TryParse(this.d, out this.f);
					IL_EC:
					num2 = 12;
					result = (this.b == this.f);
					IL_FE:
					goto IL_184;
					IL_103:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_145:
					goto IL_179;
					IL_147:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_157:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_147;
				}
				IL_179:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_184:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x060026D1 RID: 9937 RVA: 0x001074F8 File Offset: 0x001056F8
			internal bool c()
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
					this.g = "";
					IL_14:
					num2 = 3;
					if (Operators.CompareString(this.a, "", true) != 0 && Operators.CompareString(this.b, "", true) != 0)
					{
						goto IL_45;
					}
					IL_3C:
					num2 = 4;
					result = false;
					goto IL_181;
					IL_45:
					num2 = 5;
					this.d = this.a.Substring(this.a * 2, this.a);
					IL_66:
					num2 = 6;
					this.j = this.a;
					IL_74:
					num2 = 7;
					int.TryParse(this.c, out this.g);
					IL_88:
					num2 = 8;
					this.c = O00O0_oo_.O__o00o0.Ooo..hidprop3;
					IL_9A:
					num2 = 9;
					int num3 = 0;
					do
					{
						IL_A0:
						num2 = 10;
						this.g += Conversions.ToString((int)((this.c[num3] - '\u0001') % '\t' + '\u0001'));
						IL_CD:
						num2 = 11;
						num3++;
					}
					while (num3 <= 3);
					IL_DB:
					num2 = 12;
					int.TryParse(this.g, out this.g);
					IL_F0:
					num2 = 13;
					int.TryParse(this.d, out this.f);
					IL_105:
					num2 = 14;
					if (Operators.CompareString(o__Oo__OOO0_.MD5Encrypt((this.g + this.f).ToString()), this.m + this.n, true) != 0 && Operators.CompareString(o__Oo__OOO0_.MD5Encrypt(Math.Abs(this.g - this.f).ToString()), this.m + this.n, true) != 0)
					{
						goto IL_17C;
					}
					IL_175:
					num2 = 15;
					result = true;
					goto IL_181;
					IL_17C:
					num2 = 17;
					result = false;
					IL_181:
					goto IL_21B;
					IL_186:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_1DC:
					goto IL_210;
					IL_1DE:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_1EE:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_1DE;
				}
				IL_210:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_21B:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x060026D2 RID: 9938 RVA: 0x00107748 File Offset: 0x00105948
			private void a()
			{
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					"(" + this.e + this.f + ")",
					"(" + this.e + this.f + ")"
				});
				if (dataRow != null && !dataRow.IsNull("Config"))
				{
					string[] array = o__Oo__OOO0_.oo00__O0_._oO.(dataRow["Config"].ToString(), O_0_O_00_.oO0o._oo0oO.(this.h), o__Oo__OOO0_.MD5Encrypt(this.h)).Split(new char[]
					{
						'|'
					});
					this.b = array[0];
					this.a = array[1];
				}
			}

			// Token: 0x04001000 RID: 4096
			private string a;

			// Token: 0x04001001 RID: 4097
			private string b;

			// Token: 0x04001002 RID: 4098
			private int a;

			// Token: 0x04001003 RID: 4099
			private string c;

			// Token: 0x04001004 RID: 4100
			private string d;

			// Token: 0x04001005 RID: 4101
			private int b;

			// Token: 0x04001006 RID: 4102
			private int c;

			// Token: 0x04001007 RID: 4103
			private int d;

			// Token: 0x04001008 RID: 4104
			private int e;

			// Token: 0x04001009 RID: 4105
			private int f;

			// Token: 0x0400100A RID: 4106
			private string e;

			// Token: 0x0400100B RID: 4107
			private string f;

			// Token: 0x0400100C RID: 4108
			private string g;

			// Token: 0x0400100D RID: 4109
			private string h;

			// Token: 0x0400100E RID: 4110
			private string i;

			// Token: 0x0400100F RID: 4111
			private int g;

			// Token: 0x04001010 RID: 4112
			private string j;

			// Token: 0x04001011 RID: 4113
			private string k;

			// Token: 0x04001012 RID: 4114
			private string l;

			// Token: 0x04001013 RID: 4115
			private string m;

			// Token: 0x04001014 RID: 4116
			private string n;
		}
	}
}
