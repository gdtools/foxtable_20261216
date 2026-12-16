using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using C1.Win.C1Input;
using Foxtable.My;

namespace Foxtable
{
	// Token: 0x02000316 RID: 790
	[ComVisible(true)]
	public class Output
	{
		// Token: 0x06002AFB RID: 11003 RVA: 0x0012E054 File Offset: 0x0012C254
		[o_00__("2642")]
		public static void Show(string Message)
		{
			if (Output.ooo_Ooo0.o. != null && !Output.ooo_Ooo0.o..IsDisposed)
			{
				if (Message == null)
				{
					Message = "";
				}
				C1TextBox c1TextBox = Output.ooo_Ooo0.o..O0ooOO._oo.();
				c1TextBox.AppendText(Message);
				c1TextBox.AppendText("\r\n");
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x0012E090 File Offset: 0x0012C290
		public static void Clear()
		{
			if (Output.ooo_Ooo0.o. != null && !Output.ooo_Ooo0.o..IsDisposed)
			{
				Output.ooo_Ooo0.o..O0ooOO._oo.().Value = null;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x0012E0B7 File Offset: 0x0012C2B7
		[o_00__("0435")]
		public static Output.Log Logs
		{
			get
			{
				if (!Output.ooo_Ooo0.o..ContainsKey(Key))
				{
					Output.ooo_Ooo0.o..Add(Key, new Output.Log());
				}
				return Output.ooo_Ooo0.o.[Key];
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x0012E0E1 File Offset: 0x0012C2E1
		public static Dictionary<string, Output.Log> Logs
		{
			get
			{
				return Output.ooo_Ooo0.o.;
			}
		}

		// Token: 0x0400117B RID: 4475
		private static Dictionary<string, Output.Log> <<EMPTY_NAME>> = new Dictionary<string, Output.Log>();

		// Token: 0x0400117C RID: 4476
		internal static o\u3000_\u3000\u3000o <<EMPTY_NAME>>;

		// Token: 0x02000317 RID: 791
		[o_00__("0435")]
		[ComVisible(true)]
		public class Log
		{
			// Token: 0x06002AFF RID: 11007 RVA: 0x0012E0E8 File Offset: 0x0012C2E8
			public Log()
			{
				this.Builder = new StringBuilder();
			}

			// Token: 0x17000A24 RID: 2596
			// (get) Token: 0x06002B00 RID: 11008 RVA: 0x0012E0FB File Offset: 0x0012C2FB
			// (set) Token: 0x06002B01 RID: 11009 RVA: 0x0012E103 File Offset: 0x0012C303
			private virtual StringBuilder Builder { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

			// Token: 0x06002B02 RID: 11010 RVA: 0x0012E10C File Offset: 0x0012C30C
			public void Add(string Message)
			{
				if (this.Builder.Length > 0)
				{
					this.Builder.Append("\r\n");
				}
				this.Builder.Append(Message);
			}

			// Token: 0x06002B03 RID: 11011 RVA: 0x0012E13A File Offset: 0x0012C33A
			public void Clear()
			{
				if (this.Builder.Length > 0)
				{
					this.Builder.Remove(0, this.Builder.Length);
				}
			}

			// Token: 0x06002B04 RID: 11012 RVA: 0x0012E164 File Offset: 0x0012C364
			public void Save(string FileName, bool Append)
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(FileName))
				{
					c.oo0o__o00O._.().FileSystem.WriteAllText(FileName, "\r\n", Append);
				}
				c.oo0o__o00O._.().FileSystem.WriteAllText(FileName, this.Builder.ToString(), Append);
				this.Clear();
			}

			// Token: 0x0400117D RID: 4477
			[CompilerGenerated]
			[AccessedThroughProperty("Builder")]
			private StringBuilder <<EMPTY_NAME>>;
		}
	}
}
