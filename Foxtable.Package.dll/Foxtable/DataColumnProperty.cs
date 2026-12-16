using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000325 RID: 805
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class DataColumnProperty
	{
		// Token: 0x06002BB2 RID: 11186 RVA: 0x0013101C File Offset: 0x0012F21C
		public DataColumnProperty(DataCol A_0)
		{
			this.O_.OOOo. = A_0;
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x0013102C File Offset: 0x0012F22C
		// (set) Token: 0x06002BB4 RID: 11188 RVA: 0x00131057 File Offset: 0x0012F257
		[Browsable(false)]
		public string Caption
		{
			get
			{
				string result;
				if (this.O_.OOOo. != null)
				{
					result = this.O_.OOOo..Caption;
				}
				else
				{
					result = this.O_.OOOo.;
				}
				return result;
			}
			set
			{
				if (this.O_.OOOo. != null)
				{
					this.O_.OOOo..Caption = value;
					return;
				}
				this.O_.OOOo. = value;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x00131075 File Offset: 0x0012F275
		// (set) Token: 0x06002BB6 RID: 11190 RVA: 0x00131082 File Offset: 0x0012F282
		[o_oo_oOo__(0.0)]
		[DisplayName("允许编辑")]
		[DefaultValue(true)]
		[Category("基本属性")]
		public bool AllowEdit
		{
			get
			{
				return this.O_.OOOo..AllowEdit;
			}
			set
			{
				this.O_.OOOo..AllowEdit = value;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x00131090 File Offset: 0x0012F290
		// (set) Token: 0x06002BB8 RID: 11192 RVA: 0x0013109D File Offset: 0x0012F29D
		[Category("基本属性")]
		[DisplayName("禁止重复")]
		[DefaultValue(false)]
		[o_oo_oOo__(0.1)]
		public bool Unique
		{
			get
			{
				return this.O_.OOOo..Unique;
			}
			set
			{
				this.O_.OOOo..Unique = value;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x001310AB File Offset: 0x0012F2AB
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x001310B8 File Offset: 0x0012F2B8
		[Category("基本属性")]
		[DisplayName("默认值")]
		[o_oo_oOo__(0.11)]
		public string DefaultValue
		{
			get
			{
				return this.O_.OOOo..DefaultValue;
			}
			set
			{
				this.O_.OOOo..DefaultValue = value;
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x001310C6 File Offset: 0x0012F2C6
		// (set) Token: 0x06002BBC RID: 11196 RVA: 0x001310D3 File Offset: 0x0012F2D3
		[DefaultValue(0)]
		[o_oo_oOo__(0.2)]
		[Category("基本属性")]
		[DisplayName("中文输入")]
		[Description("选择本列时，是否自动关闭或打开中文输入模式，等于模拟Shift健。")]
		public BooleanEnum ImeMode
		{
			get
			{
				return this.O_.OOOo..ImeMode;
			}
			set
			{
				this.O_.OOOo..ImeMode = value;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x001310E1 File Offset: 0x0012F2E1
		// (set) Token: 0x06002BBE RID: 11198 RVA: 0x001310EE File Offset: 0x0012F2EE
		[DisplayName("输入掩码")]
		[o_oo_oOo__(2.0)]
		[Category("基本属性")]
		public string EditMask
		{
			get
			{
				return this.O_.OOOo..EditMask;
			}
			set
			{
				this.O_.OOOo..EditMask = value;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x001310FC File Offset: 0x0012F2FC
		// (set) Token: 0x06002BC0 RID: 11200 RVA: 0x00131109 File Offset: 0x0012F309
		[o_oo_oOo__(4.0)]
		[Category("基本属性")]
		[DefaultValue(0)]
		[DisplayName("数据对齐")]
		public TextAlignEnum TextAlign
		{
			get
			{
				return this.O_.OOOo..TextAlign;
			}
			set
			{
				this.O_.OOOo..TextAlign = value;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x00131117 File Offset: 0x0012F317
		// (set) Token: 0x06002BC2 RID: 11202 RVA: 0x00131124 File Offset: 0x0012F324
		[o_oo_oOo__(5.0)]
		[Category("基本属性")]
		[DisplayName("标题对齐")]
		[DefaultValue(0)]
		public TextAlignEnum TextAlignFixed
		{
			get
			{
				return this.O_.OOOo..TextAlignFixed;
			}
			set
			{
				this.O_.OOOo..TextAlignFixed = value;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x00131132 File Offset: 0x0012F332
		// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x0013113F File Offset: 0x0012F33F
		[Description("在记录窗口显示的缩写标题。")]
		[DisplayName("缩写标题")]
		[o_oo_oOo__(6.0)]
		[Category("记录窗口")]
		public string ShortCaption
		{
			get
			{
				return this.O_.OOOo..ShortCaption;
			}
			set
			{
				this.O_.OOOo..ShortCaption = value;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x0013114D File Offset: 0x0012F34D
		// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x0013115A File Offset: 0x0012F35A
		[Category("记录窗口")]
		[o_oo_oOo__(6.1)]
		[DisplayName("行高倍数")]
		public int RecordRowHeight
		{
			get
			{
				return this.O_.OOOo..RecordRowHeight;
			}
			set
			{
				this.O_.OOOo..RecordRowHeight = Math.Max(1, Math.Min(value, 20));
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x00131175 File Offset: 0x0012F375
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x00131182 File Offset: 0x0012F382
		[o_oo_oOo__(7.0)]
		[Category("记录窗口")]
		[DisplayName("在记录窗口显示")]
		[Description("是否在记录窗口显示此列。")]
		[DefaultValue(0)]
		public BooleanEnum ShowInRecordGrid
		{
			get
			{
				return this.O_.OOOo..ShowInRecordGrid;
			}
			set
			{
				this.O_.OOOo..ShowInRecordGrid = value;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x00131190 File Offset: 0x0012F390
		// (set) Token: 0x06002BCA RID: 11210 RVA: 0x0013119D File Offset: 0x0012F39D
		[DefaultValue(false)]
		[o_oo_oOo__(9.0)]
		[Category("基本属性")]
		[Description("对于日期列或者数值列，是否自动显示下拉日历或下拉计算器来输入数据。")]
		[DisplayName("使用内置输入器")]
		public bool UsetBuildInEditor
		{
			get
			{
				return this.O_.OOOo..UsetBuildInEditor;
			}
			set
			{
				this.O_.OOOo..UsetBuildInEditor = value;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x001311AB File Offset: 0x0012F3AB
		// (set) Token: 0x06002BCC RID: 11212 RVA: 0x001311B8 File Offset: 0x0012F3B8
		[DefaultValue(0)]
		[o_oo_oOo__(20.0)]
		[Category("基本属性")]
		[DisplayName("日期时间格式")]
		public DateTimeFormatEnum DateTimeFormat
		{
			get
			{
				return this.O_.OOOo..DateTimeFormat;
			}
			set
			{
				this.O_.OOOo..DateTimeFormat = value;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x001311C6 File Offset: 0x0012F3C6
		// (set) Token: 0x06002BCE RID: 11214 RVA: 0x001311D3 File Offset: 0x0012F3D3
		[Description("设置逻辑值的字符显示，例如：男;女")]
		[o_oo_oOo__(21.0)]
		[DisplayName("逻辑格式")]
		[Category("基本属性")]
		public string BooleanFormat
		{
			get
			{
				return this.O_.OOOo..BooleanFormat;
			}
			set
			{
				this.O_.OOOo..BooleanFormat = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x001311E1 File Offset: 0x0012F3E1
		// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x001311EE File Offset: 0x0012F3EE
		[o_oo_oOo__(8.1)]
		[Category("扩展")]
		[DisplayName("扩展列类型")]
		[DefaultValue(0)]
		public ExtendColumnTypeEnum ExtendColumnType
		{
			get
			{
				return this.O_.OOOo..ExtendColumnType;
			}
			set
			{
				this.O_.OOOo..ExtendColumnType = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002BD1 RID: 11217 RVA: 0x001311FC File Offset: 0x0012F3FC
		// (set) Token: 0x06002BD2 RID: 11218 RVA: 0x00131209 File Offset: 0x0012F409
		[DefaultValue(false)]
		[DisplayName("远程文件")]
		[o_oo_oOo__(8.11)]
		[Category("扩展")]
		public bool Remote
		{
			get
			{
				return this.O_.OOOo..Remote;
			}
			set
			{
				this.O_.OOOo..Remote = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x00131217 File Offset: 0x0012F417
		// (set) Token: 0x06002BD4 RID: 11220 RVA: 0x00131224 File Offset: 0x0012F424
		[DisplayName("服务器地址")]
		[o_oo_oOo__(8.12)]
		[Category("扩展")]
		public string Host
		{
			get
			{
				return this.O_.OOOo..Host;
			}
			set
			{
				this.O_.OOOo..Host = value;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x00131232 File Offset: 0x0012F432
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x0013123F File Offset: 0x0012F43F
		[DisplayName("用户名")]
		[Category("扩展")]
		[o_oo_oOo__(8.13)]
		public string Account
		{
			get
			{
				return this.O_.OOOo..Account;
			}
			set
			{
				this.O_.OOOo..Account = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x0013124D File Offset: 0x0012F44D
		// (set) Token: 0x06002BD8 RID: 11224 RVA: 0x0013125A File Offset: 0x0012F45A
		[o_oo_oOo__(8.14)]
		[Category("扩展")]
		[DisplayName("用户密码")]
		public string Password
		{
			get
			{
				return this.O_.OOOo..Password;
			}
			set
			{
				this.O_.OOOo..Password = value;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x00131268 File Offset: 0x0012F468
		// (set) Token: 0x06002BDA RID: 11226 RVA: 0x00131275 File Offset: 0x0012F475
		[DefaultValue(false)]
		[o_oo_oOo__(8.141)]
		[Category("扩展")]
		[DisplayName("UTF8编码")]
		public bool UTF8
		{
			get
			{
				return this.O_.OOOo..UTF8;
			}
			set
			{
				this.O_.OOOo..UTF8 = value;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x00131283 File Offset: 0x0012F483
		// (set) Token: 0x06002BDC RID: 11228 RVA: 0x00131290 File Offset: 0x0012F490
		[DefaultValue(21)]
		[o_oo_oOo__(8.142)]
		[DisplayName("端口号")]
		[Category("扩展")]
		public int Port
		{
			get
			{
				return this.O_.OOOo..Port;
			}
			set
			{
				this.O_.OOOo..Port = value;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x0013129E File Offset: 0x0012F49E
		// (set) Token: 0x06002BDE RID: 11230 RVA: 0x001312AB File Offset: 0x0012F4AB
		[DisplayName("根目录")]
		[o_oo_oOo__(8.15)]
		[Category("扩展")]
		public string RootDir
		{
			get
			{
				return this.O_.OOOo..RootDir;
			}
			set
			{
				this.O_.OOOo..RootDir = value;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x001312B9 File Offset: 0x0012F4B9
		// (set) Token: 0x06002BE0 RID: 11232 RVA: 0x001312C6 File Offset: 0x0012F4C6
		[DefaultValue(",")]
		[o_oo_oOo__(8.2)]
		[Category("扩展")]
		[DisplayName("多值分隔符")]
		public string Separator
		{
			get
			{
				return this.O_.OOOo..Separator;
			}
			set
			{
				if (value != null && value.Length == 1)
				{
					this.O_.OOOo..Separator = value;
				}
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x001312E0 File Offset: 0x0012F4E0
		// (set) Token: 0x06002BE2 RID: 11234 RVA: 0x001312ED File Offset: 0x0012F4ED
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[Category("扩展")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[o_oo_oOo__(8.21)]
		[DisplayName("存放目录")]
		public string FolderName
		{
			get
			{
				return this.O_.OOOo..DefaultFolder;
			}
			set
			{
				this.O_.OOOo..DefaultFolder = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x001312FB File Offset: 0x0012F4FB
		// (set) Token: 0x06002BE4 RID: 11236 RVA: 0x00131308 File Offset: 0x0012F508
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[o_oo_oOo__(8.22)]
		[Category("扩展")]
		[DisplayName("来源目录")]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		public string SourceFolder
		{
			get
			{
				return this.O_.OOOo..SourceFolder;
			}
			set
			{
				this.O_.OOOo..SourceFolder = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x00131316 File Offset: 0x0012F516
		// (set) Token: 0x06002BE6 RID: 11238 RVA: 0x00131323 File Offset: 0x0012F523
		[DefaultValue(1)]
		[Description("在文件列或者图片列中，增加项目的时候，是否自动将该项目对应的文件复制到本地。")]
		[Category("扩展")]
		[o_oo_oOo__(8.3)]
		[DisplayName("自动复制附件")]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.O_.OOOo..AutoCopyAttachFile;
			}
			set
			{
				this.O_.OOOo..AutoCopyAttachFile = value;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x00131331 File Offset: 0x0012F531
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x0013133E File Offset: 0x0012F53E
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
		[o_oo_oOo__(8.3)]
		[Category("扩展")]
		[DisplayName("自动删除附件")]
		[DefaultValue(2)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.O_.OOOo..AutoDeleteAttachFile;
			}
			set
			{
				this.O_.OOOo..AutoDeleteAttachFile = value;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x0013134C File Offset: 0x0012F54C
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x00131359 File Offset: 0x0012F559
		[DisplayName("文件类型筛选")]
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
		[o_oo_oOo__(8.4)]
		[Category("扩展")]
		public string FileFilter
		{
			get
			{
				return this.O_.OOOo..FileFilter;
			}
			set
			{
				this.O_.OOOo..FileFilter = value;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x00131367 File Offset: 0x0012F567
		// (set) Token: 0x06002BEC RID: 11244 RVA: 0x00131374 File Offset: 0x0012F574
		[DisplayName("自动下载图片")]
		[DefaultValue(true)]
		[o_oo_oOo__(8.5)]
		[Category("扩展")]
		[Description("是否自动下载远程图片。")]
		public bool AutoDownload
		{
			get
			{
				return this.O_.OOOo..AutoDownload;
			}
			set
			{
				this.O_.OOOo..AutoDownload = value;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x00131382 File Offset: 0x0012F582
		// (set) Token: 0x06002BEE RID: 11246 RVA: 0x0013138F File Offset: 0x0012F58F
		[Category("扩展")]
		[o_oo_oOo__(8.6)]
		[DisplayName("自动更新文件")]
		[Description("是否自动更新远程文件")]
		[DefaultValue(true)]
		public bool AutoUpdate
		{
			get
			{
				return this.O_.OOOo..AutoUpdate;
			}
			set
			{
				this.O_.OOOo..AutoUpdate = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x0013139D File Offset: 0x0012F59D
		// (set) Token: 0x06002BF0 RID: 11248 RVA: 0x001313AA File Offset: 0x0012F5AA
		[Category("数值格式")]
		[o_oo_oOo__(1.0)]
		[Description("表中允许显示的最大小数位数，此设置不会影响现有数据的值，而对于新输入的数据，将删除多余的小数部分。")]
		[DefaultValue(4)]
		[DisplayName("最大小数位数")]
		public int Decimals
		{
			get
			{
				return this.O_.OOOo..Decimals;
			}
			set
			{
				this.O_.OOOo..Decimals = value;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06002BF1 RID: 11249 RVA: 0x001313B8 File Offset: 0x0012F5B8
		// (set) Token: 0x06002BF2 RID: 11250 RVA: 0x001313C5 File Offset: 0x0012F5C5
		[o_oo_oOo__(1.1)]
		[Category("数值格式")]
		[DefaultValue(false)]
		[Description("当数据的实际小数位数小于\"最大小数位数\"的设置值时，是否用0补充。")]
		[DisplayName("固定小数位数")]
		public bool FixedDecimals
		{
			get
			{
				return this.O_.OOOo..FixedDecimals;
			}
			set
			{
				this.O_.OOOo..FixedDecimals = value;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x001313D3 File Offset: 0x0012F5D3
		// (set) Token: 0x06002BF4 RID: 11252 RVA: 0x001313E0 File Offset: 0x0012F5E0
		[Description("设置在小数点左边固定显示的整数位数，例如此属性设为3，数值1将显示为\"001\"。默认值为0，表示不固定。")]
		[o_oo_oOo__(1.2)]
		[Category("数值格式")]
		[DisplayName("固定整数位数")]
		[DefaultValue(0)]
		public int FixedDigits
		{
			get
			{
				return this.O_.OOOo..FixedDigits;
			}
			set
			{
				this.O_.OOOo..FixedDigits = value;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x001313EE File Offset: 0x0012F5EE
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x001313FB File Offset: 0x0012F5FB
		[Category("数值格式")]
		[o_oo_oOo__(2.0)]
		[DisplayName("显示千位分隔符")]
		[DefaultValue(false)]
		public bool ThousandSeparator
		{
			get
			{
				return this.O_.OOOo..ThousandSeparator;
			}
			set
			{
				this.O_.OOOo..ThousandSeparator = value;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x00131409 File Offset: 0x0012F609
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x00131416 File Offset: 0x0012F616
		[Category("数值格式")]
		[DefaultValue(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("按百分比格式显示")]
		public bool PercentStyle
		{
			get
			{
				return this.O_.OOOo..PercentStyle;
			}
			set
			{
				this.O_.OOOo..PercentStyle = value;
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x00131424 File Offset: 0x0012F624
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x00131431 File Offset: 0x0012F631
		[Category("数值格式")]
		[DefaultValue(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("显示货币符号")]
		public bool ShowCurrencySymbol
		{
			get
			{
				return this.O_.OOOo..ShowCurrencySymbol;
			}
			set
			{
				this.O_.OOOo..ShowCurrencySymbol = value;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x0013143F File Offset: 0x0012F63F
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x0013144C File Offset: 0x0012F64C
		[Category("数值格式")]
		[o_oo_oOo__(5.0)]
		[DisplayName("自定义货币符号")]
		[Description("货币符号默认为人民币符号，可利用此属性设置为其他货币符号。")]
		public string CurrencySymbol
		{
			get
			{
				return this.O_.OOOo..CurrencySymbol;
			}
			set
			{
				this.O_.OOOo..CurrencySymbol = value;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x0013145A File Offset: 0x0012F65A
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x00131467 File Offset: 0x0012F667
		[Category("列窗口")]
		[DefaultValue(0)]
		[o_oo_oOo__(15.0)]
		[DisplayName("停靠位置")]
		public DockAreaEnum DockArea
		{
			get
			{
				return this.O_.OOOo..DockArea;
			}
			set
			{
				this.O_.OOOo..DockArea = value;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x00131475 File Offset: 0x0012F675
		// (set) Token: 0x06002C00 RID: 11264 RVA: 0x00131482 File Offset: 0x0012F682
		[DefaultValue(false)]
		[o_oo_oOo__(16.0)]
		[Category("列窗口")]
		[DisplayName("独立停靠")]
		public bool DockTitle
		{
			get
			{
				return this.O_.OOOo..DockTitle;
			}
			set
			{
				this.O_.OOOo..DockTitle = value;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x00131490 File Offset: 0x0012F690
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x0013149D File Offset: 0x0012F69D
		[DisplayName("自动打开")]
		[DefaultValue(true)]
		[o_oo_oOo__(17.0)]
		[Category("列窗口")]
		[Description("打开项目的时候，是否自动打开此列窗口！")]
		public bool AutoOpen
		{
			get
			{
				return this.O_.OOOo..AutoOpen;
			}
			set
			{
				this.O_.OOOo..AutoOpen = value;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x001314AB File Offset: 0x0012F6AB
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x001314B8 File Offset: 0x0012F6B8
		[Category("列窗口")]
		[DefaultValue(false)]
		[o_oo_oOo__(18.0)]
		[DisplayName("自动隐藏")]
		public bool AutoHide
		{
			get
			{
				return this.O_.OOOo..AutoHide;
			}
			set
			{
				this.O_.OOOo..AutoHide = value;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x001314C6 File Offset: 0x0012F6C6
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x001314D3 File Offset: 0x0012F6D3
		[o_oo_oOo__(19.0)]
		[DefaultValue(true)]
		[DisplayName("显示标题")]
		[Category("列窗口")]
		public bool ShowCaption
		{
			get
			{
				return this.O_.OOOo..ShowCaption;
			}
			set
			{
				this.O_.OOOo..ShowCaption = value;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x001314E1 File Offset: 0x0012F6E1
		// (set) Token: 0x06002C08 RID: 11272 RVA: 0x001314EE File Offset: 0x0012F6EE
		[DefaultValue(true)]
		[Category("列窗口")]
		[DisplayName("允许关闭")]
		[o_oo_oOo__(20.0)]
		public bool AllowClose
		{
			get
			{
				return this.O_.OOOo..AllowClose;
			}
			set
			{
				this.O_.OOOo..AllowClose = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x001314FC File Offset: 0x0012F6FC
		// (set) Token: 0x06002C0A RID: 11274 RVA: 0x00131509 File Offset: 0x0012F709
		[Description("此属性需要重新打开窗口才会生效！")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("列窗口")]
		[o_oo_oOo__(21.0)]
		[DisplayName("自定义图标")]
		public string DockImage
		{
			get
			{
				return this.O_.OOOo..CustomImage;
			}
			set
			{
				this.O_.OOOo..CustomImage = value;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x00131517 File Offset: 0x0012F717
		// (set) Token: 0x06002C0C RID: 11276 RVA: 0x00131524 File Offset: 0x0012F724
		[Description("允许用户直接输入不在列表项目中的值")]
		[o_oo_oOo__(6.0)]
		[DisplayName("允许直接输入")]
		[Category("列表项目")]
		[DefaultValue(true)]
		[MergableProperty(false)]
		public bool AllowEditValue
		{
			get
			{
				return this.O_.OOOo..AllowEditValue;
			}
			set
			{
				this.O_.OOOo..AllowEditValue = value;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x00131532 File Offset: 0x0012F732
		// (set) Token: 0x06002C0E RID: 11278 RVA: 0x0013153F File Offset: 0x0012F73F
		[Description("在手工输入的时候，是否提供相似项目协助用户完成输入。")]
		[Category("列表项目")]
		[DefaultValue(false)]
		[MergableProperty(false)]
		[o_oo_oOo__(6.1)]
		[DisplayName("启用输入助手")]
		public bool AutoComplete
		{
			get
			{
				return this.O_.OOOo..AutoComplete;
			}
			set
			{
				this.O_.OOOo..AutoComplete = value;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x0013154D File Offset: 0x0012F74D
		// (set) Token: 0x06002C10 RID: 11280 RVA: 0x0013155A File Offset: 0x0012F75A
		[o_oo_oOo__(1.0)]
		[Category("列表项目")]
		[Description("可将常见值设置在列表项目中，输入的时候会自动出现一个下拉列表框，供用户选择，不同的值之间用符号|隔开，例如：博士|硕士|本科")]
		[DisplayName("自定义项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		public string ComboList
		{
			get
			{
				return this.O_.OOOo..ComboList;
			}
			set
			{
				this.O_.OOOo..ComboList = value;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x00131568 File Offset: 0x0012F768
		// (set) Token: 0x06002C12 RID: 11282 RVA: 0x00131575 File Offset: 0x0012F775
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		public string DisplayMember
		{
			get
			{
				return this.O_.OOOo..DisplayMember;
			}
			set
			{
				this.O_.OOOo..DisplayMember = value;
				if (Operators.CompareString(this.O_.OOOo..ValueMember, "", true) == 0)
				{
					this.O_.OOOo..ValueMember = value;
				}
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002C13 RID: 11283 RVA: 0x001315A7 File Offset: 0x0012F7A7
		// (set) Token: 0x06002C14 RID: 11284 RVA: 0x001315B4 File Offset: 0x0012F7B4
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("取值列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		public string ValueMember
		{
			get
			{
				return this.O_.OOOo..ValueMember;
			}
			set
			{
				this.O_.OOOo..ValueMember = value;
				if (Operators.CompareString(this.O_.OOOo..DisplayMember, "", true) == 0)
				{
					this.O_.OOOo..DisplayMember = value;
				}
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x001315E6 File Offset: 0x0012F7E6
		// (set) Token: 0x06002C16 RID: 11286 RVA: 0x001315F3 File Offset: 0x0012F7F3
		[Editor(typeof(O0o_OoO_o), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[DisplayName("目录树文件")]
		[o_o_o___("目录树文件(*.foxtr)|*.foxtr")]
		[Category("目录树列表")]
		public string TreeFile
		{
			get
			{
				return this.O_.OOOo..TreeFile;
			}
			set
			{
				this.O_.OOOo..TreeFile = value;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x00131601 File Offset: 0x0012F801
		// (set) Token: 0x06002C18 RID: 11288 RVA: 0x0013160E File Offset: 0x0012F80E
		[TypeConverter(typeof(o0_oO__O0__))]
		[Description("根据此表数据生成目录树")]
		[o_oo_oOo__(2.0)]
		[DisplayName("目录树表")]
		[Category("目录树列表")]
		public string TreeDataTable
		{
			get
			{
				return this.O_.OOOo..TreeSourceTable;
			}
			set
			{
				this.O_.OOOo..TreeSourceTable = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002C19 RID: 11289 RVA: 0x0013161C File Offset: 0x0012F81C
		// (set) Token: 0x06002C1A RID: 11290 RVA: 0x00131629 File Offset: 0x0012F829
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Category("目录树列表")]
		[DisplayName("目录树列")]
		[Description("指定用于生成目录树的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
		public string TreeBuildCols
		{
			get
			{
				return this.O_.OOOo..TreeBuildCols;
			}
			set
			{
				this.O_.OOOo..TreeBuildCols = value;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002C1B RID: 11291 RVA: 0x00131637 File Offset: 0x0012F837
		// (set) Token: 0x06002C1C RID: 11292 RVA: 0x00131644 File Offset: 0x0012F844
		[o_oo_oOo__(4.0)]
		[DisplayName("数据来源列")]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[Description("指定用于提交数据的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
		[Category("目录树列表")]
		public string TreeSourceCols
		{
			get
			{
				return this.O_.OOOo..TreeSourceCols;
			}
			set
			{
				this.O_.OOOo..TreeSourceCols = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002C1D RID: 11293 RVA: 0x00131652 File Offset: 0x0012F852
		// (set) Token: 0x06002C1E RID: 11294 RVA: 0x0013165F File Offset: 0x0012F85F
		[Description("指定用于接收数据的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[Category("目录树列表")]
		[o_oo_oOo__(5.0)]
		[DisplayName("数据接收列")]
		public string TreeReceiveCols
		{
			get
			{
				return this.O_.OOOo..TreeReceiveCols;
			}
			set
			{
				this.O_.OOOo..TreeReceiveCols = value;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x0013166D File Offset: 0x0012F86D
		// (set) Token: 0x06002C20 RID: 11296 RVA: 0x0013167A File Offset: 0x0012F87A
		[DisplayName("过滤条件")]
		[o_oo_oOo__(5.1)]
		[Category("目录树列表")]
		public string TreeFilter
		{
			get
			{
				return this.O_.OOOo..TreeFilter;
			}
			set
			{
				this.O_.OOOo..TreeFilter = value;
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x00131688 File Offset: 0x0012F888
		// (set) Token: 0x06002C22 RID: 11298 RVA: 0x00131695 File Offset: 0x0012F895
		[DisplayName("目录树宽度")]
		[ooOO_0o__oO(true)]
		[DefaultValue(0)]
		[Category("目录树列表")]
		[o_oo_oOo__(6.0)]
		public int TreeWidth
		{
			get
			{
				return this.O_.OOOo..DropDownWidth;
			}
			set
			{
				this.O_.OOOo..DropDownWidth = value;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x001316A3 File Offset: 0x0012F8A3
		// (set) Token: 0x06002C24 RID: 11300 RVA: 0x001316B0 File Offset: 0x0012F8B0
		[ooOO_0o__oO(true)]
		[DefaultValue(0)]
		[Category("目录树列表")]
		[DisplayName("目录树高度")]
		[o_oo_oOo__(7.0)]
		public int TreeHeight
		{
			get
			{
				return this.O_.OOOo..DropDownHeight;
			}
			set
			{
				this.O_.OOOo..DropDownHeight = value;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002C25 RID: 11301 RVA: 0x001316BE File Offset: 0x0012F8BE
		// (set) Token: 0x06002C26 RID: 11302 RVA: 0x001316CB File Offset: 0x0012F8CB
		[DefaultValue('\\')]
		[DisplayName("路径分割符")]
		[o_oo_oOo__(8.0)]
		[Category("目录树列表")]
		public char TreePathSeparator
		{
			get
			{
				return this.O_.OOOo..TreePathSeparator;
			}
			set
			{
				this.O_.OOOo..TreePathSeparator = value;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002C27 RID: 11303 RVA: 0x001316D9 File Offset: 0x0012F8D9
		// (set) Token: 0x06002C28 RID: 11304 RVA: 0x001316E6 File Offset: 0x0012F8E6
		[Category("目录树列表")]
		[DefaultValue(false)]
		[DisplayName("分割内容")]
		[o_oo_oOo__(9.0)]
		public bool TreeSeparateContent
		{
			get
			{
				return this.O_.OOOo..TreeSeparateContent;
			}
			set
			{
				this.O_.OOOo..TreeSeparateContent = value;
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x001316F4 File Offset: 0x0012F8F4
		// (set) Token: 0x06002C2A RID: 11306 RVA: 0x00131701 File Offset: 0x0012F901
		[DefaultValue('|')]
		[o_oo_oOo__(10.0)]
		[Category("目录树列表")]
		[DisplayName("内容分割符")]
		public char TreeContentSeparator
		{
			get
			{
				return this.O_.OOOo..TreeContentSeparator;
			}
			set
			{
				this.O_.OOOo..TreeContentSeparator = value;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x0013170F File Offset: 0x0012F90F
		// (set) Token: 0x06002C2C RID: 11308 RVA: 0x0013171C File Offset: 0x0012F91C
		[o_oo_oOo__(2.0)]
		[TypeConverter(typeof(o0_oO__O0__))]
		[DisplayName("数据表")]
		[Category("列表项目")]
		[Description("候选项目来源表")]
		[MergableProperty(false)]
		public string DataSource
		{
			get
			{
				return this.O_.OOOo..DataSource;
			}
			set
			{
				this.O_.OOOo..DataSource = value;
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.ValueMember = "";
					this.DisplayMember = "";
					return;
				}
				DataSet dataSet = this.O_.OOOo..BaseColumn.Table.DataSet;
				if (dataSet != null && dataSet.Tables.Contains(value))
				{
					if (Operators.CompareString(this.DisplayMember, "", true) > 0 && !dataSet.Tables[value].Columns.Contains(this.DisplayMember))
					{
						this.DisplayMember = "";
					}
					if (Operators.CompareString(this.ValueMember, "", true) > 0 && !dataSet.Tables[value].Columns.Contains(this.ValueMember))
					{
						this.ValueMember = "";
					}
				}
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x001317FE File Offset: 0x0012F9FE
		// (set) Token: 0x06002C2E RID: 11310 RVA: 0x0013180B File Offset: 0x0012FA0B
		[o_oo_oOo__(5.0)]
		[MergableProperty(false)]
		[Category("列表项目")]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[DisplayName("过滤条件")]
		public string DataFilter
		{
			get
			{
				return this.O_.OOOo..DataFilter;
			}
			set
			{
				this.O_.OOOo..DataFilter = value;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x00131819 File Offset: 0x0012FA19
		// (set) Token: 0x06002C30 RID: 11312 RVA: 0x00131826 File Offset: 0x0012FA26
		[o_oo_oOo__(5.1)]
		[TypeConverter(typeof(Oo00))]
		[MergableProperty(false)]
		[Description("用于设置下拉列表行的排序方式！")]
		[DisplayName("排序方式")]
		[Category("列表项目")]
		public string DataSort
		{
			get
			{
				return this.O_.OOOo..DataSort;
			}
			set
			{
				this.O_.OOOo..DataSort = value;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x00131834 File Offset: 0x0012FA34
		// (set) Token: 0x06002C32 RID: 11314 RVA: 0x00131841 File Offset: 0x0012FA41
		[o_oo_oOo__(7.0)]
		[MergableProperty(false)]
		[DisplayName("多列显示")]
		[Category("列表项目")]
		[DefaultValue(false)]
		[Description("是否分多列显示项目。")]
		public bool MultiColumn
		{
			get
			{
				return this.O_.OOOo..MultiColumn;
			}
			set
			{
				this.O_.OOOo..MultiColumn = value;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x0013184F File Offset: 0x0012FA4F
		// (set) Token: 0x06002C34 RID: 11316 RVA: 0x0013185C File Offset: 0x0012FA5C
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(false)]
		[o_oo_oOo__(8.0)]
		[Category("列表项目")]
		[DefaultValue(0)]
		[DisplayName("每列宽度")]
		public int ColumnWidth
		{
			get
			{
				return this.O_.OOOo..ColumnWidth;
			}
			set
			{
				this.O_.OOOo..ColumnWidth = value;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x0013186A File Offset: 0x0012FA6A
		// (set) Token: 0x06002C36 RID: 11318 RVA: 0x00131877 File Offset: 0x0012FA77
		[MergableProperty(false)]
		[o_oo_oOo__(10.0)]
		[DisplayName("下拉宽度")]
		[Description("指定下拉列表的宽度，设为0使用默认宽度")]
		[DefaultValue(0)]
		[Category("列表项目")]
		public int DropDownWidth
		{
			get
			{
				return this.O_.OOOo..DropDownWidth;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(60, value);
				}
				this.O_.OOOo..DropDownWidth = value;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x00131892 File Offset: 0x0012FA92
		// (set) Token: 0x06002C38 RID: 11320 RVA: 0x0013189F File Offset: 0x0012FA9F
		[DisplayName("下拉高度")]
		[o_oo_oOo__(11.0)]
		[Category("列表项目")]
		[Description("指定下拉列表的高度，设为0使用默认高度")]
		[MergableProperty(false)]
		[DefaultValue(0)]
		public int DropDownHeight
		{
			get
			{
				return this.O_.OOOo..DropDownHeight;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(28, value);
				}
				this.O_.OOOo..DropDownHeight = value;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x001318BA File Offset: 0x0012FABA
		// (set) Token: 0x06002C3A RID: 11322 RVA: 0x001318C7 File Offset: 0x0012FAC7
		[DefaultValue(11)]
		[o_oo_oOo__(12.0)]
		[MergableProperty(false)]
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示")]
		[Category("列表项目")]
		[DisplayName("最多显示项目数")]
		public int MaxDropDownItems
		{
			get
			{
				return this.O_.OOOo..MaxDropDownItems;
			}
			set
			{
				value = Math.Max(1, value);
				this.O_.OOOo..MaxDropDownItems = value;
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x001318DE File Offset: 0x0012FADE
		// (set) Token: 0x06002C3C RID: 11324 RVA: 0x001318EB File Offset: 0x0012FAEB
		[MergableProperty(true)]
		[DefaultValue(6)]
		[o_oo_oOo__(13.0)]
		[Category("列表项目")]
		[DisplayName("项目间距")]
		[Description("列表项目间距，单位为像素")]
		public int ItemSpacing
		{
			get
			{
				return this.O_.OOOo..ItemSpacing;
			}
			set
			{
				this.O_.OOOo..ItemSpacing = value;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x001318F9 File Offset: 0x0012FAF9
		// (set) Token: 0x06002C3E RID: 11326 RVA: 0x00131906 File Offset: 0x0012FB06
		[Category("字典")]
		[o_oo_oOo__(7.0)]
		[DisplayName("数据字典")]
		[Description("通过数据字典，可将数据显示为描述性的文本。")]
		[DefaultValue(0)]
		public DataMapTypeEnum DataMapType
		{
			get
			{
				return this.O_.OOOo..DataMapType;
			}
			set
			{
				this.O_.OOOo..DataMapType = value;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x00131914 File Offset: 0x0012FB14
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x00131921 File Offset: 0x0012FB21
		[Description("通过图片字典，可将数据显示为图形")]
		[Category("字典")]
		[o_oo_oOo__(8.0)]
		[DefaultValue(0)]
		[DisplayName("图形字典")]
		public ImageMapTypeEnum ImageMapType
		{
			get
			{
				return this.O_.OOOo..ImageMapType;
			}
			set
			{
				this.O_.OOOo..ImageMapType = value;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x0013192F File Offset: 0x0012FB2F
		// (set) Token: 0x06002C42 RID: 11330 RVA: 0x0013193C File Offset: 0x0012FB3C
		[o_oo_oOo__(9.0)]
		[Description("如果设置了图形字典，在单元格中是同时显示文字和图形，还是仅仅显示图形。")]
		[Category("字典")]
		[DisplayName("文本和图形")]
		[DefaultValue(true)]
		public bool ImageAndText
		{
			get
			{
				return this.O_.OOOo..ImageAndText;
			}
			set
			{
				this.O_.OOOo..ImageAndText = value;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x0013194A File Offset: 0x0012FB4A
		// (set) Token: 0x06002C44 RID: 11332 RVA: 0x00131957 File Offset: 0x0012FB57
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMap
		{
			get
			{
				return this.O_.OOOo..DataMap;
			}
			set
			{
				this.O_.OOOo..DataMap = value;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002C45 RID: 11333 RVA: 0x00131965 File Offset: 0x0012FB65
		// (set) Token: 0x06002C46 RID: 11334 RVA: 0x00131972 File Offset: 0x0012FB72
		[DefaultValue("")]
		[Browsable(false)]
		public string ImageMap
		{
			get
			{
				return this.O_.OOOo..ImageMap;
			}
			set
			{
				this.O_.OOOo..ImageMap = value;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x00131980 File Offset: 0x0012FB80
		// (set) Token: 0x06002C48 RID: 11336 RVA: 0x0013198D File Offset: 0x0012FB8D
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMapTable
		{
			get
			{
				return this.O_.OOOo..DataMapTable;
			}
			set
			{
				this.O_.OOOo..DataMapTable = value;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x0013199B File Offset: 0x0012FB9B
		// (set) Token: 0x06002C4A RID: 11338 RVA: 0x001319A8 File Offset: 0x0012FBA8
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMapListColumns
		{
			get
			{
				return this.O_.OOOo..DataMapListColumns;
			}
			set
			{
				this.O_.OOOo..DataMapListColumns = value;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x001319B6 File Offset: 0x0012FBB6
		// (set) Token: 0x06002C4C RID: 11340 RVA: 0x001319C3 File Offset: 0x0012FBC3
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMapValueColumn
		{
			get
			{
				return this.O_.OOOo..DataMapValueColumn;
			}
			set
			{
				this.O_.OOOo..DataMapValueColumn = value;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002C4D RID: 11341 RVA: 0x001319D1 File Offset: 0x0012FBD1
		// (set) Token: 0x06002C4E RID: 11342 RVA: 0x001319DE File Offset: 0x0012FBDE
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMapListColumn
		{
			get
			{
				return this.O_.OOOo..DataMapListColumn;
			}
			set
			{
				this.O_.OOOo..DataMapListColumn = value;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x001319EC File Offset: 0x0012FBEC
		// (set) Token: 0x06002C50 RID: 11344 RVA: 0x001319F9 File Offset: 0x0012FBF9
		[Browsable(false)]
		[DefaultValue("")]
		public string DataMapFilter
		{
			get
			{
				return this.O_.OOOo..DataMapFilter;
			}
			set
			{
				this.O_.OOOo..DataMapFilter = value;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x00131A07 File Offset: 0x0012FC07
		// (set) Token: 0x06002C52 RID: 11346 RVA: 0x00131A14 File Offset: 0x0012FC14
		[Browsable(false)]
		[DefaultValue("")]
		public string DataMapSort
		{
			get
			{
				return this.O_.OOOo..DataMapSort;
			}
			set
			{
				this.O_.OOOo..DataMapSort = value;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x00131A22 File Offset: 0x0012FC22
		// (set) Token: 0x06002C54 RID: 11348 RVA: 0x00131A2F File Offset: 0x0012FC2F
		[DefaultValue("")]
		[Browsable(false)]
		public string MultiDataMap
		{
			get
			{
				return this.O_.OOOo..MultiDataMap;
			}
			set
			{
				this.O_.OOOo..MultiDataMap = value;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x00131A3D File Offset: 0x0012FC3D
		// (set) Token: 0x06002C56 RID: 11350 RVA: 0x00131A4A File Offset: 0x0012FC4A
		[DefaultValue(false)]
		[Browsable(false)]
		public bool MultiDataMapAutoKeys
		{
			get
			{
				return this.O_.OOOo..MultiDataMapAutoKeys;
			}
			set
			{
				this.O_.OOOo..MultiDataMapAutoKeys = value;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x00131A58 File Offset: 0x0012FC58
		// (set) Token: 0x06002C58 RID: 11352 RVA: 0x00131A65 File Offset: 0x0012FC65
		[DefaultValue(0)]
		[Browsable(false)]
		public int MultiDataMapDisplayCol
		{
			get
			{
				return this.O_.OOOo..MultiDataMapDisplayCol;
			}
			set
			{
				this.O_.OOOo..MultiDataMapDisplayCol = value;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002C59 RID: 11353 RVA: 0x00131A73 File Offset: 0x0012FC73
		// (set) Token: 0x06002C5A RID: 11354 RVA: 0x00131A80 File Offset: 0x0012FC80
		[Browsable(false)]
		[DefaultValue(0)]
		public int MultiDataMapValueCol
		{
			get
			{
				return this.O_.OOOo..MultiDataMapValueCol;
			}
			set
			{
				this.O_.OOOo..MultiDataMapValueCol = value;
			}
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x00131A90 File Offset: 0x0012FC90
		internal void Apply()
		{
			this.O_.OOOo..OO._oOO0_OO. = null;
			this.O_.OOOo..O0_o.0__o0O_.();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this.O_.OOOo..DataTable)
					{
						try
						{
							foreach (Col col in table.Cols)
							{
								if (col.DataCol == this.O_.OOOo.)
								{
									col.o0._.();
								}
							}
						}
						finally
						{
							IEnumerator<Col> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x040011BA RID: 4538
		internal DataCol <<EMPTY_NAME>>;

		// Token: 0x040011BB RID: 4539
		private string <<EMPTY_NAME>>;
	}
}
