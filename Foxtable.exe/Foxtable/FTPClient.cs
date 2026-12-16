using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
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
	/// <summary>
	/// FTP客户端
	/// </summary>
	// Token: 0x020002DB RID: 731
	[ComVisible(true)]
	[o_00__("1410")]
	public class FTPClient
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06002844 RID: 10308 RVA: 0x001232B8 File Offset: 0x001214B8
		// (remove) Token: 0x06002845 RID: 10309 RVA: 0x001232F0 File Offset: 0x001214F0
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
		// (add) Token: 0x06002846 RID: 10310 RVA: 0x00123328 File Offset: 0x00121528
		// (remove) Token: 0x06002847 RID: 10311 RVA: 0x00123360 File Offset: 0x00121560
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
		// (add) Token: 0x06002848 RID: 10312 RVA: 0x00123398 File Offset: 0x00121598
		// (remove) Token: 0x06002849 RID: 10313 RVA: 0x001233D0 File Offset: 0x001215D0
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
		// (add) Token: 0x0600284A RID: 10314 RVA: 0x00123408 File Offset: 0x00121608
		// (remove) Token: 0x0600284B RID: 10315 RVA: 0x00123440 File Offset: 0x00121640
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
		// (add) Token: 0x0600284C RID: 10316 RVA: 0x00123478 File Offset: 0x00121678
		// (remove) Token: 0x0600284D RID: 10317 RVA: 0x001234B0 File Offset: 0x001216B0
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
		// (add) Token: 0x0600284E RID: 10318 RVA: 0x001234E8 File Offset: 0x001216E8
		// (remove) Token: 0x0600284F RID: 10319 RVA: 0x00123520 File Offset: 0x00121720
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
		// (add) Token: 0x06002850 RID: 10320 RVA: 0x00123558 File Offset: 0x00121758
		// (remove) Token: 0x06002851 RID: 10321 RVA: 0x00123590 File Offset: 0x00121790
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
		// (add) Token: 0x06002852 RID: 10322 RVA: 0x001235C8 File Offset: 0x001217C8
		// (remove) Token: 0x06002853 RID: 10323 RVA: 0x00123600 File Offset: 0x00121800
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
		// (add) Token: 0x06002854 RID: 10324 RVA: 0x00123638 File Offset: 0x00121838
		// (remove) Token: 0x06002855 RID: 10325 RVA: 0x00123670 File Offset: 0x00121870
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
		// (add) Token: 0x06002856 RID: 10326 RVA: 0x001236A8 File Offset: 0x001218A8
		// (remove) Token: 0x06002857 RID: 10327 RVA: 0x001236E0 File Offset: 0x001218E0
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

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x00123715 File Offset: 0x00121915
		// (set) Token: 0x06002859 RID: 10329 RVA: 0x00123720 File Offset: 0x00121920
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

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x00123763 File Offset: 0x00121963
		// (set) Token: 0x0600285B RID: 10331 RVA: 0x0012376C File Offset: 0x0012196C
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

		// Token: 0x0600285C RID: 10332 RVA: 0x001237B0 File Offset: 0x001219B0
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

		// Token: 0x0600285D RID: 10333 RVA: 0x001238C6 File Offset: 0x00121AC6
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

		// Token: 0x0600285E RID: 10334 RVA: 0x00123900 File Offset: 0x00121B00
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

		/// <summary>
		/// 逻辑型，判断FTP是否已经连接成功
		/// </summary>
		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x00123955 File Offset: 0x00121B55
		// (set) Token: 0x06002860 RID: 10336 RVA: 0x00123960 File Offset: 0x00121B60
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

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x001239DC File Offset: 0x00121BDC
		// (set) Token: 0x06002862 RID: 10338 RVA: 0x00123A0A File Offset: 0x00121C0A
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

		/// <summary>
		/// 整数型，默认为21，用于指定FTP端口号
		/// </summary>
		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002863 RID: 10339 RVA: 0x00123A13 File Offset: 0x00121C13
		// (set) Token: 0x06002864 RID: 10340 RVA: 0x00123A1B File Offset: 0x00121C1B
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

		/// <summary>
		/// 整数型，用于设置尝试操作的毫秒数，默认为10000，也就是10秒
		/// </summary>
		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06002865 RID: 10341 RVA: 0x00123A24 File Offset: 0x00121C24
		// (set) Token: 0x06002866 RID: 10342 RVA: 0x00123A2C File Offset: 0x00121C2C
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

		/// <summary>
		/// 返回或设置FTP服务器地址，可以是域名或IP地址
		/// </summary>
		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06002867 RID: 10343 RVA: 0x00123A35 File Offset: 0x00121C35
		// (set) Token: 0x06002868 RID: 10344 RVA: 0x00123A3D File Offset: 0x00121C3D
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

		/// <summary>
		/// 返回或设置登录用户名
		/// </summary>
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x00123A46 File Offset: 0x00121C46
		// (set) Token: 0x0600286A RID: 10346 RVA: 0x00123A4E File Offset: 0x00121C4E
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

		/// <summary>
		/// 返回或设置登录密码
		/// </summary>
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x00123A57 File Offset: 0x00121C57
		// (set) Token: 0x0600286C RID: 10348 RVA: 0x00123A5F File Offset: 0x00121C5F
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

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x00123A68 File Offset: 0x00121C68
		// (set) Token: 0x0600286E RID: 10350 RVA: 0x00123A70 File Offset: 0x00121C70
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

		/// <summary>
		/// 逻辑型，是否使用UTF8编码
		/// </summary>
		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x00123AC9 File Offset: 0x00121CC9
		// (set) Token: 0x06002870 RID: 10352 RVA: 0x00123AD8 File Offset: 0x00121CD8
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

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x00123AF9 File Offset: 0x00121CF9
		// (set) Token: 0x06002872 RID: 10354 RVA: 0x00123B01 File Offset: 0x00121D01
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

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x00123B2C File Offset: 0x00121D2C
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x00123B34 File Offset: 0x00121D34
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

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x00123B5F File Offset: 0x00121D5F
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x00123B67 File Offset: 0x00121D67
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

		/// <summary>
		/// 返回或设置根目录
		/// </summary>
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x00123B70 File Offset: 0x00121D70
		// (set) Token: 0x06002878 RID: 10360 RVA: 0x00123B78 File Offset: 0x00121D78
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

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x00123BEE File Offset: 0x00121DEE
		// (set) Token: 0x0600287A RID: 10362 RVA: 0x00123BF6 File Offset: 0x00121DF6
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的上传按钮是否可用
		/// </summary>
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x00123BFF File Offset: 0x00121DFF
		// (set) Token: 0x0600287C RID: 10364 RVA: 0x00123C07 File Offset: 0x00121E07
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的下载按钮是否可用
		/// </summary>
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x00123C10 File Offset: 0x00121E10
		// (set) Token: 0x0600287E RID: 10366 RVA: 0x00123C18 File Offset: 0x00121E18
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的重命名按钮是否可用
		/// </summary>
		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x00123C21 File Offset: 0x00121E21
		// (set) Token: 0x06002880 RID: 10368 RVA: 0x00123C29 File Offset: 0x00121E29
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的删除按钮是否可用
		/// </summary>
		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x00123C32 File Offset: 0x00121E32
		// (set) Token: 0x06002882 RID: 10370 RVA: 0x00123C3A File Offset: 0x00121E3A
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的新建文件夹按钮是否可用
		/// </summary>
		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002883 RID: 10371 RVA: 0x00123C43 File Offset: 0x00121E43
		// (set) Token: 0x06002884 RID: 10372 RVA: 0x00123C4B File Offset: 0x00121E4B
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

		/// <summary>
		/// 逻辑型，用于决定Ftp管理器中的打开文件按钮是否可用
		/// </summary>
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002885 RID: 10373 RVA: 0x00123C54 File Offset: 0x00121E54
		// (set) Token: 0x06002886 RID: 10374 RVA: 0x00123C5C File Offset: 0x00121E5C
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

		// Token: 0x06002887 RID: 10375 RVA: 0x00123C68 File Offset: 0x00121E68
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

		/// <summary>
		/// 打开FTP管理器
		/// </summary>
		// Token: 0x06002888 RID: 10376 RVA: 0x00123CAF File Offset: 0x00121EAF
		public void OpenManager()
		{
			new k0(this, this.RootDir).ShowDialog();
		}

		/// <summary>
		/// 打开FTP管理器
		/// </summary>
		/// <param name="Curdir">指定一个目录，管理器打开后会自动定位到这个目录</param>
		// Token: 0x06002889 RID: 10377 RVA: 0x00123CC3 File Offset: 0x00121EC3
		public void OpenManager(string Curdir)
		{
			new k0(this, Curdir).ShowDialog();
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x00123CD4 File Offset: 0x00121ED4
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

		/// <summary>
		/// 打开一个对话框，用于从ftp上选择文件，返回一个字符串集合，返回选择的一个或多个文件
		/// </summary>
		// Token: 0x0600288B RID: 10379 RVA: 0x00123D18 File Offset: 0x00121F18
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

		/// <summary>
		/// 打开一个对话框，用于从ftp上选择文件，返回一个字符串集合，返回选择的一个或多个文件
		/// </summary>
		/// <param name="Curdir">指定一个目录，对话框打开后会自动定位到这个目录</param>
		// Token: 0x0600288C RID: 10380 RVA: 0x00123D4C File Offset: 0x00121F4C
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

		// Token: 0x0600288D RID: 10381 RVA: 0x00123D7C File Offset: 0x00121F7C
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

		/// <summary>
		/// 打开一个对话框，用于从ftp上选择一个目录，返回选择的目录
		/// </summary>
		// Token: 0x0600288E RID: 10382 RVA: 0x00123DA8 File Offset: 0x00121FA8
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

		/// <summary>
		/// 打开一个对话框，用于从ftp上选择一个目录，返回选择的目录
		/// </summary>
		/// <param name="Curdir">指定一个目录，对话框打开后会自动定位到这个目录</param>
		// Token: 0x0600288F RID: 10383 RVA: 0x00123DDC File Offset: 0x00121FDC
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

		/// <summary>
		/// 连接FTP，如果连接成功，返回True，否则返回False。
		/// </summary>
		// Token: 0x06002890 RID: 10384 RVA: 0x00123E0C File Offset: 0x0012200C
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

		/// <summary>
		/// 断开FTP连接
		/// </summary>
		// Token: 0x06002891 RID: 10385 RVA: 0x00124160 File Offset: 0x00122360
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

		/// <summary>
		/// 用于返回FTP服务器指定目录下的全部文件名，以字符串集合的形式返回
		/// </summary>
		/// <param name="path">可选参数，用于指定目录，如果省略，则返回当前目录下的全部文件名</param>
		// Token: 0x06002892 RID: 10386 RVA: 0x001241AC File Offset: 0x001223AC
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

		/// <summary>
		/// 于返回FTP服务器指定目录下的全部子目录，以字符串集合的形式返回
		/// </summary>
		/// <param name="path">可选参数，用于指定目录，如果省略，则返回当前目录下的全部子目录名</param>
		// Token: 0x06002893 RID: 10387 RVA: 0x001243D0 File Offset: 0x001225D0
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

		// Token: 0x06002894 RID: 10388 RVA: 0x00124454 File Offset: 0x00122654
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> GetDirectoryList(string pth = "")
		{
			return this.GetDirList(pth);
		}

		/// <summary>
		/// 返回FTP服务器指定目录下的全部文件和子目录，包括文件的名称、修改时间和大小，各项之间用符号*分隔
		/// </summary>
		/// <param name="path">可选参数，用于指定目录，如果省略，则返回当前目录下的全部子目录名</param>
		// Token: 0x06002895 RID: 10389 RVA: 0x00124460 File Offset: 0x00122660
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

		/// <summary>
		/// 返回ftp上指定文件的大小，以字节为单位
		/// </summary>
		/// <param name="fileName">文件名，含相对路径</param>
		// Token: 0x06002896 RID: 10390 RVA: 0x001249E0 File Offset: 0x00122BE0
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

		/// <summary>
		/// 返回ftp上指定文件最后一次修改的日期时间
		/// </summary>
		/// <param name="fileName">文件名，含相对路径</param>
		// Token: 0x06002897 RID: 10391 RVA: 0x00124A5C File Offset: 0x00122C5C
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

		// Token: 0x06002898 RID: 10392 RVA: 0x00124BD7 File Offset: 0x00122DD7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DateTime GetFileDate(string fileName)
		{
			return this.GetFileTime(fileName);
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x00124BE0 File Offset: 0x00122DE0
		internal void <<EMPTY_NAME>>()
		{
			if (this.AsyncState == o__o0_O0.Oo.00_.)
			{
				this.AsyncState = o__o0_O0.O__0_0.0__o__.;
			}
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x00124BF4 File Offset: 0x00122DF4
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

		/// <summary>
		/// 从FTP上下载文件
		/// </summary>
		/// <param name="remFileName">要下载的文件，含路径</param>
		/// <param name="locFileName">保存下载文件的文件名和路径</param>
		/// <param name="ShowUI">可选参数，逻辑型，是否显示下载进度，默认为False</param>
		// Token: 0x0600289B RID: 10395 RVA: 0x00124C4C File Offset: 0x00122E4C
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

		// Token: 0x0600289C RID: 10396 RVA: 0x00124CCC File Offset: 0x00122ECC
		internal void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			FTPClient.o_0oO_o0_ parameter = new FTPClient.o_0oO_o0_(A_0, A_1, A_2);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.O0o._0.));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x00124D08 File Offset: 0x00122F08
		private void <<EMPTY_NAME>>(object A_0)
		{
			FTPClient.o_0oO_o0_ o_0oO_o0_ = (FTPClient.o_0oO_o0_)A_0;
			this.O_oO__0.oooOO.(o_0oO_o0_.OOO0_o0.O_O., o_0oO_o0_.o0Oo0O_00O0.o., o_0oO_o0_.OOO0_o0.O_O.);
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x00124D38 File Offset: 0x00122F38
		private void UpLoadAsync1(object p)
		{
			FTPClient.Oo_oo oo_oo = (FTPClient.Oo_oo)p;
			this.o_00Oo__.o.(oo_oo.OOO0_o0.O_O., oo_oo.o0Oo0O_00O0.o., oo_oo.OOO0_o0.O_O.);
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x00124D68 File Offset: 0x00122F68
		internal void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			FTPClient.Oo_oo parameter = new FTPClient.Oo_oo(A_0, A_1, A_2);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.UpLoadAsync1));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x00124DA4 File Offset: 0x00122FA4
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

		// Token: 0x060028A1 RID: 10401 RVA: 0x00125438 File Offset: 0x00123638
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			FTPClient.O0OOo parameter = new FTPClient.O0OOo(A_0, A_1);
			this.O_00__Oo.oO. = new Thread(new ParameterizedThreadStart(this.O_oO__0.oooOO.));
			this.O_00__Oo.oO..Start(parameter);
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x00125470 File Offset: 0x00123670
		private void <<EMPTY_NAME>>(object A_0)
		{
			FTPClient.O0OOo o0OOo = (FTPClient.O0OOo)A_0;
			this.o_O0oo.O___0.(o0OOo.OOO0_o0.O_O., o0OOo.o0Oo0O_00O0.o.);
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0012549C File Offset: 0x0012369C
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

		// Token: 0x060028A4 RID: 10404 RVA: 0x001257D8 File Offset: 0x001239D8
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

		/// <summary>
		/// 上传文件到当前目录
		/// </summary>
		/// <param name="locfileName">要上传的本地文件，含路径</param>
		// Token: 0x060028A5 RID: 10405 RVA: 0x00125846 File Offset: 0x00123A46
		public bool Upload(string locfileName)
		{
			return this.ooo0000.OOO0.(locfileName, false);
		}

		/// <summary>
		/// 上传文件到指定目录
		/// </summary>
		/// <param name="locfileName">要上传的本地文件，含路径</param>
		/// <param name="remFileName">目标文件，含路径</param>
		/// <param name="ShowUI">逻辑型，是否显示上传进度，默认为False</param>
		// Token: 0x060028A6 RID: 10406 RVA: 0x00125850 File Offset: 0x00123A50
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

		// Token: 0x060028A7 RID: 10407 RVA: 0x00125884 File Offset: 0x00123A84
		internal bool <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			string a_ = this.CurrentDir.TrimEnd(new char[]
			{
				'/'
			}) + "/" + OO_00oOO.FileSys.GetName(A_0);
			return this.o_00Oo__.o.(A_0, a_, A_1);
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x001258C8 File Offset: 0x00123AC8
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

		// Token: 0x060028A9 RID: 10409 RVA: 0x00125D1C File Offset: 0x00123F1C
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

		/// <summary>
		/// 上传整个目录中的文件
		/// </summary>
		/// <param name="path">目录名，含路径</param>
		/// <param name="recurse">是否上传子目录中的文件</param>
		// Token: 0x060028AA RID: 10410 RVA: 0x00125D6A File Offset: 0x00123F6A
		public void UploadDirectory(string path, bool recurse)
		{
			this.UploadDirectory(path, recurse, "*.*");
		}

		/// <summary>
		/// 上传整个目录中的文件
		/// </summary>
		/// <param name="path">目录，含路径</param>
		/// <param name="recurse">是否上传子目录中的文件</param>
		/// <param name="mask">文件名筛选器,例如只上传文本文件，可以将此属性设置为"*.txt"</param>
		// Token: 0x060028AB RID: 10411 RVA: 0x00125D7C File Offset: 0x00123F7C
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

		// Token: 0x060028AC RID: 10412 RVA: 0x00125E25 File Offset: 0x00124025
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Delete(string fileName)
		{
			return this.DeleteFile(fileName);
		}

		/// <summary>
		/// 删除文件
		/// </summary>
		/// <param name="fileName">要删除的文件名，含相对路径</param>
		// Token: 0x060028AD RID: 10413 RVA: 0x00125E30 File Offset: 0x00124030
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

		/// <summary>
		/// 重命名文件
		/// </summary>
		/// <param name="oldFileName">原文件名，含路径</param>
		/// <param name="newFileName">新文件名，含路径</param>
		// Token: 0x060028AE RID: 10414 RVA: 0x00125EE8 File Offset: 0x001240E8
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

		/// <summary>
		/// 判断是否存在指定名称的文件
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		// Token: 0x060028AF RID: 10415 RVA: 0x00126014 File Offset: 0x00124214
		public bool FileExists(string FileName)
		{
			return this.GetFileList(FileName).Count > 0;
		}

		/// <summary>
		/// 判断是否存在指定名称的目录
		/// </summary>
		/// <param name="dirName">目录名，含路径</param>
		// Token: 0x060028B0 RID: 10416 RVA: 0x00126038 File Offset: 0x00124238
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

		/// <summary>
		/// 创建目录
		/// </summary>
		/// <param name="dirName">目录名，含路径</param>
		// Token: 0x060028B1 RID: 10417 RVA: 0x00126080 File Offset: 0x00124280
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

		// Token: 0x060028B2 RID: 10418 RVA: 0x00126150 File Offset: 0x00124350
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

		/// <summary>
		/// 返回或设置FTP的名称
		/// </summary>
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060028B3 RID: 10419 RVA: 0x00126210 File Offset: 0x00124410
		// (set) Token: 0x060028B4 RID: 10420 RVA: 0x00126218 File Offset: 0x00124418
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

		// Token: 0x060028B5 RID: 10421 RVA: 0x00126224 File Offset: 0x00124424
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

		/// <summary>
		/// 删除目录
		/// </summary>
		/// <param name="dirName">目录名，含路径</param>
		/// <param name="anyway">可选参数，如果设为True，将删除目录下的文件及其子目录，如果省略此参数，则只有此目录为空的时候，才能删除</param>
		// Token: 0x060028B6 RID: 10422 RVA: 0x001262E8 File Offset: 0x001244E8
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

		/// <summary>
		/// 将指定目录设置为当前目录
		/// </summary>
		/// <param name="dirName">目录名，含路径</param>
		// Token: 0x060028B7 RID: 10423 RVA: 0x00126318 File Offset: 0x00124518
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

		/// <summary>
		/// 字符型，返回FTP的当前目录
		/// </summary>
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060028B8 RID: 10424 RVA: 0x0012645C File Offset: 0x0012465C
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

		// Token: 0x060028B9 RID: 10425 RVA: 0x001264F0 File Offset: 0x001246F0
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

		// Token: 0x060028BA RID: 10426 RVA: 0x00126568 File Offset: 0x00124768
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

		// Token: 0x060028BB RID: 10427 RVA: 0x001265BC File Offset: 0x001247BC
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

		// Token: 0x060028BC RID: 10428 RVA: 0x0012677C File Offset: 0x0012497C
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_O.O_000.(A_0, false);
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x00126788 File Offset: 0x00124988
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

		// Token: 0x060028BE RID: 10430 RVA: 0x00126820 File Offset: 0x00124A20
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

		// Token: 0x060028BF RID: 10431 RVA: 0x00126A74 File Offset: 0x00124C74
		private void <<EMPTY_NAME>>()
		{
			if (this.O_00__Oo.oO. != null)
			{
				this.O_00__Oo.oO..Close();
				this.O_00__Oo.oO. = null;
			}
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x00126A90 File Offset: 0x00124C90
		private void <<EMPTY_NAME>>(object A_0, ElapsedEventArgs A_1)
		{
			if (this.Connected && this.AsyncState == o__o0_O0.O0oo.0. && (DateTime.Now - this.OO.oo_O_OO.).TotalSeconds > 30.0)
			{
				this.OO.oo_O_OO. = DateTime.Now;
				new Thread(new ThreadStart(this.O_oO__0.oooOO.)).Start();
			}
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x00126AF4 File Offset: 0x00124CF4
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

		// Token: 0x060028C2 RID: 10434 RVA: 0x00126B68 File Offset: 0x00124D68
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.oO0O._0OOO0_O. = true;
			this.Connected = false;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x00126B78 File Offset: 0x00124D78
		public static bool Ping()
		{
			return NetworkInterface.GetIsNetworkAvailable() && ShareLibriay.Network.Ping("www.baidu.com");
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x00126BA4 File Offset: 0x00124DA4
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

		// Token: 0x040010A6 RID: 4262
		private int <<EMPTY_NAME>>;

		// Token: 0x040010A7 RID: 4263
		private int <<EMPTY_NAME>>;

		// Token: 0x040010A8 RID: 4264
		private Encoding <<EMPTY_NAME>>;

		// Token: 0x040010A9 RID: 4265
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AA RID: 4266
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AB RID: 4267
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AC RID: 4268
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AD RID: 4269
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AE RID: 4270
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AF RID: 4271
		private IPAddress <<EMPTY_NAME>>;

		// Token: 0x040010B0 RID: 4272
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040010B1 RID: 4273
		private string <<EMPTY_NAME>>;

		// Token: 0x040010B2 RID: 4274
		private int <<EMPTY_NAME>>;

		// Token: 0x040010B3 RID: 4275
		private int <<EMPTY_NAME>>;

		// Token: 0x040010B4 RID: 4276
		private int <<EMPTY_NAME>>;

		// Token: 0x040010B5 RID: 4277
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B6 RID: 4278
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B7 RID: 4279
		private string <<EMPTY_NAME>>;

		// Token: 0x040010B8 RID: 4280
		private byte[] <<EMPTY_NAME>>;

		// Token: 0x040010B9 RID: 4281
		private byte[] <<EMPTY_NAME>>;

		// Token: 0x040010BA RID: 4282
		private Socket <<EMPTY_NAME>>;

		// Token: 0x040010BB RID: 4283
		private int <<EMPTY_NAME>>;

		// Token: 0x040010BC RID: 4284
		private o__o0_O0 <<EMPTY_NAME>>;

		// Token: 0x040010BD RID: 4285
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010BE RID: 4286
		private string <<EMPTY_NAME>>;

		// Token: 0x040010BF RID: 4287
		private string <<EMPTY_NAME>>;

		// Token: 0x040010C0 RID: 4288
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C1 RID: 4289
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C2 RID: 4290
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C3 RID: 4291
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C4 RID: 4292
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C5 RID: 4293
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C6 RID: 4294
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C7 RID: 4295
		[CompilerGenerated]
		private FTPClient.O0__00OO0_O <<EMPTY_NAME>>;

		// Token: 0x040010C8 RID: 4296
		[CompilerGenerated]
		private FTPClient.o00o_O <<EMPTY_NAME>>;

		// Token: 0x040010C9 RID: 4297
		[CompilerGenerated]
		private FTPClient.o_O000O_0oo0 <<EMPTY_NAME>>;

		// Token: 0x040010CA RID: 4298
		[CompilerGenerated]
		private FTPClient.O_00O_OOo00 <<EMPTY_NAME>>;

		// Token: 0x040010CB RID: 4299
		[CompilerGenerated]
		private FTPClient.Oo_O0_0 <<EMPTY_NAME>>;

		// Token: 0x040010CC RID: 4300
		[CompilerGenerated]
		private FTPClient.oo00Oo_ <<EMPTY_NAME>>;

		// Token: 0x040010CD RID: 4301
		[CompilerGenerated]
		private FTPClient.oo00_0Oo0o0 <<EMPTY_NAME>>;

		// Token: 0x040010CE RID: 4302
		[CompilerGenerated]
		private FTPClient.Oooo_000O <<EMPTY_NAME>>;

		// Token: 0x040010CF RID: 4303
		[CompilerGenerated]
		private FTPClient.OO_ <<EMPTY_NAME>>;

		// Token: 0x040010D0 RID: 4304
		[CompilerGenerated]
		private FTPClient.oOOooO__0_00 <<EMPTY_NAME>>;

		// Token: 0x040010D1 RID: 4305
		[CompilerGenerated]
		[AccessedThroughProperty("Timer")]
		private System.Timers.Timer <<EMPTY_NAME>>;

		// Token: 0x040010D2 RID: 4306
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040010D3 RID: 4307
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040010D4 RID: 4308
		internal Dictionary<string, List<string>> <<EMPTY_NAME>>;

		// Token: 0x040010D5 RID: 4309
		private Thread <<EMPTY_NAME>>;

		// Token: 0x040010D6 RID: 4310
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x040010D7 RID: 4311
		[CompilerGenerated]
		[AccessedThroughProperty("MainForm")]
		private Form <<EMPTY_NAME>>;

		// Token: 0x040010D8 RID: 4312
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040010D9 RID: 4313
		private string <<EMPTY_NAME>>;

		// Token: 0x040010DA RID: 4314
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x040010DB RID: 4315
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040010DC RID: 4316
		private StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x020002DC RID: 732
		[EditorBrowsable(EditorBrowsableState.Never)]
		public class oO_000_OOo_o : Exception
		{
			// Token: 0x060028C5 RID: 10437 RVA: 0x00126C52 File Offset: 0x00124E52
			public oO_000_OOo_o(string A_0) : base(A_0)
			{
			}

			// Token: 0x060028C6 RID: 10438 RVA: 0x00126C5B File Offset: 0x00124E5B
			public oO_000_OOo_o(string A_0, Exception A_1) : base(A_0, A_1)
			{
			}
		}

		// Token: 0x020002DD RID: 733
		// (Invoke) Token: 0x060028CA RID: 10442
		internal delegate void O0__00OO0_O(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4);

		// Token: 0x020002DE RID: 734
		// (Invoke) Token: 0x060028CE RID: 10446
		internal delegate void o00o_O(string A_0);

		// Token: 0x020002DF RID: 735
		// (Invoke) Token: 0x060028D2 RID: 10450
		internal delegate void o_O000O_0oo0(string A_0, bool A_1);

		// Token: 0x020002E0 RID: 736
		// (Invoke) Token: 0x060028D6 RID: 10454
		internal delegate void O_00O_OOo00(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4);

		// Token: 0x020002E1 RID: 737
		// (Invoke) Token: 0x060028DA RID: 10458
		internal delegate void Oo_O0_0(string A_0, string A_1);

		// Token: 0x020002E2 RID: 738
		// (Invoke) Token: 0x060028DE RID: 10462
		internal delegate void oo00Oo_(string A_0);

		// Token: 0x020002E3 RID: 739
		// (Invoke) Token: 0x060028E2 RID: 10466
		internal delegate void oo00_0Oo0o0();

		// Token: 0x020002E4 RID: 740
		// (Invoke) Token: 0x060028E6 RID: 10470
		internal delegate void Oooo_000O(string A_0);

		// Token: 0x020002E5 RID: 741
		// (Invoke) Token: 0x060028EA RID: 10474
		internal delegate void OO_(string A_0, string A_1);

		// Token: 0x020002E6 RID: 742
		// (Invoke) Token: 0x060028EE RID: 10478
		internal delegate void oOOooO__0_00(string A_0, string A_1, bool A_2);

		// Token: 0x020002E7 RID: 743
		private class o_0oO_o0_
		{
			// Token: 0x060028EF RID: 10479 RVA: 0x00126C65 File Offset: 0x00124E65
			internal o_0oO_o0_(string A_0, string A_1, bool A_2)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
				this.OOO0_o0.O_O. = A_2;
			}

			// Token: 0x040010DD RID: 4317
			internal string <<EMPTY_NAME>>;

			// Token: 0x040010DE RID: 4318
			internal string <<EMPTY_NAME>>;

			// Token: 0x040010DF RID: 4319
			internal bool <<EMPTY_NAME>>;
		}

		// Token: 0x020002E8 RID: 744
		private class Oo_oo
		{
			// Token: 0x060028F0 RID: 10480 RVA: 0x00126C82 File Offset: 0x00124E82
			internal Oo_oo(string A_0, string A_1, bool A_2)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
				this.OOO0_o0.O_O. = A_2;
			}

			// Token: 0x040010E0 RID: 4320
			internal string <<EMPTY_NAME>>;

			// Token: 0x040010E1 RID: 4321
			internal string <<EMPTY_NAME>>;

			// Token: 0x040010E2 RID: 4322
			internal bool <<EMPTY_NAME>>;
		}

		// Token: 0x020002E9 RID: 745
		private class O0OOo
		{
			// Token: 0x060028F1 RID: 10481 RVA: 0x00126C9F File Offset: 0x00124E9F
			internal O0OOo(string A_0, string A_1)
			{
				this.OOO0_o0.O_O. = A_0;
				this.o0Oo0O_00O0.o. = A_1;
			}

			// Token: 0x040010E3 RID: 4323
			internal string <<EMPTY_NAME>>;

			// Token: 0x040010E4 RID: 4324
			internal string <<EMPTY_NAME>>;
		}
	}
}
