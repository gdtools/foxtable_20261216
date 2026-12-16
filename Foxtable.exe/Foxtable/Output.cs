using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using C1.Win.C1Input;
using Foxtable.My;

namespace Foxtable
{
	/// <summary>
	/// 用于在命令窗口显示信息
	/// </summary>
	// Token: 0x02000325 RID: 805
	[ComVisible(true)]
	public class Output
	{
		/// <summary>
		/// 显示信息
		/// </summary>
		/// <param name="Message">信息</param>
		// Token: 0x06002D1A RID: 11546 RVA: 0x0014D5C4 File Offset: 0x0014B7C4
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

		/// <summary>
		/// 清除信息
		/// </summary>
		// Token: 0x06002D1B RID: 11547 RVA: 0x0014D600 File Offset: 0x0014B800
		public static void Clear()
		{
			if (Output.ooo_Ooo0.o. != null && !Output.ooo_Ooo0.o..IsDisposed)
			{
				Output.ooo_Ooo0.o..O0ooOO._oo.().Value = null;
			}
		}

		/// <summary>
		/// 获取指定名称的日志
		/// </summary>
		/// <param name="Key">日志名称</param>
		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x0014D627 File Offset: 0x0014B827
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

		/// <summary>
		/// 日志集合
		/// </summary>
		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x0014D651 File Offset: 0x0014B851
		public static Dictionary<string, Output.Log> Logs
		{
			get
			{
				return Output.ooo_Ooo0.o.;
			}
		}

		// Token: 0x0400124B RID: 4683
		private static Dictionary<string, Output.Log> <<EMPTY_NAME>> = new Dictionary<string, Output.Log>();

		// Token: 0x0400124C RID: 4684
		internal static o\u3000_\u3000\u3000o <<EMPTY_NAME>>;

		/// <summary>
		/// 日志
		/// </summary>
		// Token: 0x02000326 RID: 806
		[ComVisible(true)]
		[o_00__("0435")]
		public class Log
		{
			// Token: 0x06002D1E RID: 11550 RVA: 0x0014D658 File Offset: 0x0014B858
			public Log()
			{
				this.Builder = new StringBuilder();
			}

			// Token: 0x17000A29 RID: 2601
			// (get) Token: 0x06002D1F RID: 11551 RVA: 0x0014D66B File Offset: 0x0014B86B
			// (set) Token: 0x06002D20 RID: 11552 RVA: 0x0014D673 File Offset: 0x0014B873
			private virtual StringBuilder Builder { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

			/// <summary>
			/// 添加日志信息
			/// </summary>
			/// <param name="Message"></param>
			// Token: 0x06002D21 RID: 11553 RVA: 0x0014D67C File Offset: 0x0014B87C
			public void Add(string Message)
			{
				if (this.Builder.Length > 0)
				{
					this.Builder.Append("\r\n");
				}
				this.Builder.Append(Message);
			}

			/// <summary>
			/// 清除日志信息
			/// </summary>
			// Token: 0x06002D22 RID: 11554 RVA: 0x0014D6AA File Offset: 0x0014B8AA
			public void Clear()
			{
				if (this.Builder.Length > 0)
				{
					this.Builder.Remove(0, this.Builder.Length);
				}
			}

			/// <summary>
			/// 保存日志
			/// </summary>
			/// <param name="FileName">文件名</param>
			/// <param name="Append">如果文件已经存在，是否将信息添加到原有信息之后</param>
			// Token: 0x06002D23 RID: 11555 RVA: 0x0014D6D4 File Offset: 0x0014B8D4
			public void Save(string FileName, bool Append)
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(FileName))
				{
					c.oo0o__o00O._.().FileSystem.WriteAllText(FileName, "\r\n", Append);
				}
				c.oo0o__o00O._.().FileSystem.WriteAllText(FileName, this.Builder.ToString(), Append);
				this.Clear();
			}

			// Token: 0x0400124D RID: 4685
			[AccessedThroughProperty("Builder")]
			[CompilerGenerated]
			private StringBuilder <<EMPTY_NAME>>;
		}
	}
}
