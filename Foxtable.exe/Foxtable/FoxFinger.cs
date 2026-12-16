using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 用于指纹采集和识别
	/// </summary>
	// Token: 0x02000260 RID: 608
	[o_00__("2486")]
	[StandardModule]
	public sealed class FoxFinger
	{
		// Token: 0x06001CD2 RID: 7378 RVA: 0x000C6AF0 File Offset: 0x000C4CF0
		static FoxFinger()
		{
			if (FoxFinger.Reader == null)
			{
				FoxFinger.Reader = new oOO_oOoO();
			}
		}

		/// <summary>
		/// 启动指纹采集器
		/// </summary>
		// Token: 0x06001CD3 RID: 7379 RVA: 0x000C6B03 File Offset: 0x000C4D03
		public static void Start()
		{
			FoxFinger.Reader.O.o_O__0o.();
		}

		/// <summary>
		/// 关闭指纹采集器
		/// </summary>
		// Token: 0x06001CD4 RID: 7380 RVA: 0x000C6B0F File Offset: 0x000C4D0F
		public static void Stop()
		{
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				FoxFinger.Reader.OOO.o_0oo0oOO.();
			}
		}

		/// <summary>
		/// 登记指纹，如果登记成功，返回指纹生成的指纹模板
		/// </summary>
		// Token: 0x06001CD5 RID: 7381 RVA: 0x000C6B28 File Offset: 0x000C4D28
		public static string Enroll()
		{
			string result;
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				result = FoxFinger.Reader.o0Oo_O___.oOO.();
			}
			else
			{
				MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = "";
			}
			return result;
		}

		/// <summary>
		/// 比对指纹
		/// </summary>
		/// <param name="TemplateString">用于比对的指纹模板，事先通过Enroll方法采集</param>
		/// <param name="featuresString">用于比对的指纹特征，在FingerCapture事件捕获</param>
		// Token: 0x06001CD6 RID: 7382 RVA: 0x000C6B68 File Offset: 0x000C4D68
		public static bool Verify(string TemplateString, string featuresString)
		{
			bool result;
			if (FoxFinger.Reader.o_____.Ooo_.())
			{
				result = FoxFinger.Reader.O.o_O__0o.(TemplateString, featuresString);
			}
			else
			{
				MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			return result;
		}

		/// <summary>
		/// 返回指纹采集器的物理序列号
		/// </summary>
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000C6BA8 File Offset: 0x000C4DA8
		public static string SerialNumber
		{
			get
			{
				string result;
				if (FoxFinger.Reader.o_____.Ooo_.())
				{
					result = FoxFinger.Reader.o_____.Ooo_.();
				}
				else
				{
					MessageBox.Show("请先启动指纹采集器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = "";
				}
				return result;
			}
		}

		/// <summary>
		/// 判断指纹采集器是否已经连接并启动
		/// </summary>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x000C6BE8 File Offset: 0x000C4DE8
		public static bool Ready
		{
			get
			{
				return FoxFinger.Reader.o_____.Ooo_.();
			}
		}

		// Token: 0x04000C46 RID: 3142
		private static oOO_oOoO Reader;
	}
}
