using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000334 RID: 820
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class DataColumnProperty
	{
		// Token: 0x06002DD1 RID: 11729 RVA: 0x00150564 File Offset: 0x0014E764
		public DataColumnProperty(DataCol A_0)
		{
			this.O_.OOOo. = A_0;
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002DD2 RID: 11730 RVA: 0x00150574 File Offset: 0x0014E774
		// (set) Token: 0x06002DD3 RID: 11731 RVA: 0x0015059F File Offset: 0x0014E79F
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

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002DD4 RID: 11732 RVA: 0x001505BD File Offset: 0x0014E7BD
		// (set) Token: 0x06002DD5 RID: 11733 RVA: 0x001505CA File Offset: 0x0014E7CA
		[DisplayName("允许编辑")]
		[o_oo_oOo__(0.0)]
		[Category("基本属性")]
		[DefaultValue(true)]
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

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002DD6 RID: 11734 RVA: 0x001505D8 File Offset: 0x0014E7D8
		// (set) Token: 0x06002DD7 RID: 11735 RVA: 0x001505E5 File Offset: 0x0014E7E5
		[Category("基本属性")]
		[DisplayName("禁止重复")]
		[o_oo_oOo__(0.1)]
		[DefaultValue(false)]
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

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002DD8 RID: 11736 RVA: 0x001505F3 File Offset: 0x0014E7F3
		// (set) Token: 0x06002DD9 RID: 11737 RVA: 0x00150600 File Offset: 0x0014E800
		[DisplayName("默认值")]
		[o_oo_oOo__(0.11)]
		[Category("基本属性")]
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

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06002DDA RID: 11738 RVA: 0x0015060E File Offset: 0x0014E80E
		// (set) Token: 0x06002DDB RID: 11739 RVA: 0x0015061B File Offset: 0x0014E81B
		[o_oo_oOo__(0.2)]
		[DisplayName("中文输入")]
		[DefaultValue(0)]
		[Category("基本属性")]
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

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002DDC RID: 11740 RVA: 0x00150629 File Offset: 0x0014E829
		// (set) Token: 0x06002DDD RID: 11741 RVA: 0x00150636 File Offset: 0x0014E836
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

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002DDE RID: 11742 RVA: 0x00150644 File Offset: 0x0014E844
		// (set) Token: 0x06002DDF RID: 11743 RVA: 0x00150651 File Offset: 0x0014E851
		[DisplayName("数据对齐")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(0)]
		[Category("基本属性")]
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

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002DE0 RID: 11744 RVA: 0x0015065F File Offset: 0x0014E85F
		// (set) Token: 0x06002DE1 RID: 11745 RVA: 0x0015066C File Offset: 0x0014E86C
		[DefaultValue(0)]
		[DisplayName("标题对齐")]
		[o_oo_oOo__(5.0)]
		[Category("基本属性")]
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

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002DE2 RID: 11746 RVA: 0x0015067A File Offset: 0x0014E87A
		// (set) Token: 0x06002DE3 RID: 11747 RVA: 0x00150687 File Offset: 0x0014E887
		[Category("记录窗口")]
		[DisplayName("缩写标题")]
		[Description("在记录窗口显示的缩写标题。")]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002DE4 RID: 11748 RVA: 0x00150695 File Offset: 0x0014E895
		// (set) Token: 0x06002DE5 RID: 11749 RVA: 0x001506A2 File Offset: 0x0014E8A2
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

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002DE6 RID: 11750 RVA: 0x001506BD File Offset: 0x0014E8BD
		// (set) Token: 0x06002DE7 RID: 11751 RVA: 0x001506CA File Offset: 0x0014E8CA
		[Description("是否在记录窗口显示此列。")]
		[o_oo_oOo__(7.0)]
		[DisplayName("在记录窗口显示")]
		[DefaultValue(0)]
		[Category("记录窗口")]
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

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x001506D8 File Offset: 0x0014E8D8
		// (set) Token: 0x06002DE9 RID: 11753 RVA: 0x001506E5 File Offset: 0x0014E8E5
		[Category("基本属性")]
		[DisplayName("使用内置输入器")]
		[DefaultValue(false)]
		[o_oo_oOo__(9.0)]
		[Description("对于日期列或者数值列，是否自动显示下拉日历或下拉计算器来输入数据。")]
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

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002DEA RID: 11754 RVA: 0x001506F3 File Offset: 0x0014E8F3
		// (set) Token: 0x06002DEB RID: 11755 RVA: 0x00150700 File Offset: 0x0014E900
		[o_oo_oOo__(20.0)]
		[Category("基本属性")]
		[DisplayName("日期时间格式")]
		[DefaultValue(0)]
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

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x0015070E File Offset: 0x0014E90E
		// (set) Token: 0x06002DED RID: 11757 RVA: 0x0015071B File Offset: 0x0014E91B
		[o_oo_oOo__(21.0)]
		[DisplayName("逻辑格式")]
		[Description("设置逻辑值的字符显示，例如：男;女")]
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

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x00150729 File Offset: 0x0014E929
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x00150736 File Offset: 0x0014E936
		[DefaultValue(0)]
		[o_oo_oOo__(8.1)]
		[Category("扩展")]
		[DisplayName("扩展列类型")]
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

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x00150744 File Offset: 0x0014E944
		// (set) Token: 0x06002DF1 RID: 11761 RVA: 0x00150751 File Offset: 0x0014E951
		[o_oo_oOo__(8.11)]
		[Category("扩展")]
		[DisplayName("远程文件")]
		[DefaultValue(false)]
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

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002DF2 RID: 11762 RVA: 0x0015075F File Offset: 0x0014E95F
		// (set) Token: 0x06002DF3 RID: 11763 RVA: 0x0015076C File Offset: 0x0014E96C
		[Category("扩展")]
		[o_oo_oOo__(8.12)]
		[DisplayName("服务器地址")]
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

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x0015077A File Offset: 0x0014E97A
		// (set) Token: 0x06002DF5 RID: 11765 RVA: 0x00150787 File Offset: 0x0014E987
		[Category("扩展")]
		[o_oo_oOo__(8.13)]
		[DisplayName("用户名")]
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

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06002DF6 RID: 11766 RVA: 0x00150795 File Offset: 0x0014E995
		// (set) Token: 0x06002DF7 RID: 11767 RVA: 0x001507A2 File Offset: 0x0014E9A2
		[Category("扩展")]
		[DisplayName("用户密码")]
		[o_oo_oOo__(8.14)]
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

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x001507B0 File Offset: 0x0014E9B0
		// (set) Token: 0x06002DF9 RID: 11769 RVA: 0x001507BD File Offset: 0x0014E9BD
		[DisplayName("UTF8编码")]
		[o_oo_oOo__(8.141)]
		[Category("扩展")]
		[DefaultValue(false)]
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

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x001507CB File Offset: 0x0014E9CB
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x001507D8 File Offset: 0x0014E9D8
		[DefaultValue(21)]
		[o_oo_oOo__(8.142)]
		[Category("扩展")]
		[DisplayName("端口号")]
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

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x001507E6 File Offset: 0x0014E9E6
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x001507F3 File Offset: 0x0014E9F3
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

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x00150801 File Offset: 0x0014EA01
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x0015080E File Offset: 0x0014EA0E
		[DisplayName("多值分隔符")]
		[Category("扩展")]
		[DefaultValue(",")]
		[o_oo_oOo__(8.2)]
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

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x00150828 File Offset: 0x0014EA28
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x00150835 File Offset: 0x0014EA35
		[o_oo_oOo__(8.21)]
		[Category("扩展")]
		[DisplayName("存放目录")]
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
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

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x00150843 File Offset: 0x0014EA43
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x00150850 File Offset: 0x0014EA50
		[o_oo_oOo__(8.22)]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[DisplayName("来源目录")]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		[Category("扩展")]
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

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x0015085E File Offset: 0x0014EA5E
		// (set) Token: 0x06002E05 RID: 11781 RVA: 0x0015086B File Offset: 0x0014EA6B
		[o_oo_oOo__(8.3)]
		[DefaultValue(1)]
		[Category("扩展")]
		[DisplayName("自动复制附件")]
		[Description("在文件列或者图片列中，增加项目的时候，是否自动将该项目对应的文件复制到本地。")]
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

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x00150879 File Offset: 0x0014EA79
		// (set) Token: 0x06002E07 RID: 11783 RVA: 0x00150886 File Offset: 0x0014EA86
		[DefaultValue(2)]
		[o_oo_oOo__(8.3)]
		[Category("扩展")]
		[DisplayName("自动删除附件")]
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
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

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x00150894 File Offset: 0x0014EA94
		// (set) Token: 0x06002E09 RID: 11785 RVA: 0x001508A1 File Offset: 0x0014EAA1
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
		[Category("扩展")]
		[DisplayName("文件类型筛选")]
		[o_oo_oOo__(8.4)]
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

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06002E0A RID: 11786 RVA: 0x001508AF File Offset: 0x0014EAAF
		// (set) Token: 0x06002E0B RID: 11787 RVA: 0x001508BC File Offset: 0x0014EABC
		[Description("是否自动下载远程图片。")]
		[o_oo_oOo__(8.5)]
		[DefaultValue(true)]
		[DisplayName("自动下载图片")]
		[Category("扩展")]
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

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x001508CA File Offset: 0x0014EACA
		// (set) Token: 0x06002E0D RID: 11789 RVA: 0x001508D7 File Offset: 0x0014EAD7
		[o_oo_oOo__(8.6)]
		[DefaultValue(true)]
		[DisplayName("自动更新文件")]
		[Description("是否自动更新远程文件")]
		[Category("扩展")]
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

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x001508E5 File Offset: 0x0014EAE5
		// (set) Token: 0x06002E0F RID: 11791 RVA: 0x001508F2 File Offset: 0x0014EAF2
		[Description("表中允许显示的最大小数位数，此设置不会影响现有数据的值，而对于新输入的数据，将删除多余的小数部分。")]
		[o_oo_oOo__(1.0)]
		[Category("数值格式")]
		[DisplayName("最大小数位数")]
		[DefaultValue(4)]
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

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x00150900 File Offset: 0x0014EB00
		// (set) Token: 0x06002E11 RID: 11793 RVA: 0x0015090D File Offset: 0x0014EB0D
		[Category("数值格式")]
		[Description("当数据的实际小数位数小于\"最大小数位数\"的设置值时，是否用0补充。")]
		[o_oo_oOo__(1.1)]
		[DisplayName("固定小数位数")]
		[DefaultValue(false)]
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

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x0015091B File Offset: 0x0014EB1B
		// (set) Token: 0x06002E13 RID: 11795 RVA: 0x00150928 File Offset: 0x0014EB28
		[o_oo_oOo__(1.2)]
		[Description("设置在小数点左边固定显示的整数位数，例如此属性设为3，数值1将显示为\"001\"。默认值为0，表示不固定。")]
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

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x00150936 File Offset: 0x0014EB36
		// (set) Token: 0x06002E15 RID: 11797 RVA: 0x00150943 File Offset: 0x0014EB43
		[DisplayName("显示千位分隔符")]
		[o_oo_oOo__(2.0)]
		[Category("数值格式")]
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

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x00150951 File Offset: 0x0014EB51
		// (set) Token: 0x06002E17 RID: 11799 RVA: 0x0015095E File Offset: 0x0014EB5E
		[o_oo_oOo__(3.0)]
		[DefaultValue(false)]
		[DisplayName("按百分比格式显示")]
		[Category("数值格式")]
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

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x0015096C File Offset: 0x0014EB6C
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x00150979 File Offset: 0x0014EB79
		[DefaultValue(false)]
		[o_oo_oOo__(4.0)]
		[Category("数值格式")]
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

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x00150987 File Offset: 0x0014EB87
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x00150994 File Offset: 0x0014EB94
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

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x001509A2 File Offset: 0x0014EBA2
		// (set) Token: 0x06002E1D RID: 11805 RVA: 0x001509AF File Offset: 0x0014EBAF
		[DisplayName("停靠位置")]
		[o_oo_oOo__(15.0)]
		[Category("列窗口")]
		[DefaultValue(0)]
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

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x001509BD File Offset: 0x0014EBBD
		// (set) Token: 0x06002E1F RID: 11807 RVA: 0x001509CA File Offset: 0x0014EBCA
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

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x001509D8 File Offset: 0x0014EBD8
		// (set) Token: 0x06002E21 RID: 11809 RVA: 0x001509E5 File Offset: 0x0014EBE5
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

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x001509F3 File Offset: 0x0014EBF3
		// (set) Token: 0x06002E23 RID: 11811 RVA: 0x00150A00 File Offset: 0x0014EC00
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

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x00150A0E File Offset: 0x0014EC0E
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x00150A1B File Offset: 0x0014EC1B
		[o_oo_oOo__(19.0)]
		[DisplayName("显示标题")]
		[DefaultValue(true)]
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

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x00150A29 File Offset: 0x0014EC29
		// (set) Token: 0x06002E27 RID: 11815 RVA: 0x00150A36 File Offset: 0x0014EC36
		[Category("列窗口")]
		[o_oo_oOo__(20.0)]
		[DisplayName("允许关闭")]
		[DefaultValue(true)]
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

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x00150A44 File Offset: 0x0014EC44
		// (set) Token: 0x06002E29 RID: 11817 RVA: 0x00150A51 File Offset: 0x0014EC51
		[Category("列窗口")]
		[Description("此属性需要重新打开窗口才会生效！")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x00150A5F File Offset: 0x0014EC5F
		// (set) Token: 0x06002E2B RID: 11819 RVA: 0x00150A6C File Offset: 0x0014EC6C
		[Description("允许用户直接输入不在列表项目中的值")]
		[Category("列表项目")]
		[o_oo_oOo__(6.0)]
		[DefaultValue(true)]
		[DisplayName("允许直接输入")]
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

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x00150A7A File Offset: 0x0014EC7A
		// (set) Token: 0x06002E2D RID: 11821 RVA: 0x00150A87 File Offset: 0x0014EC87
		[o_oo_oOo__(6.1)]
		[MergableProperty(false)]
		[Description("在手工输入的时候，是否提供相似项目协助用户完成输入。")]
		[DefaultValue(false)]
		[Category("列表项目")]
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

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x00150A95 File Offset: 0x0014EC95
		// (set) Token: 0x06002E2F RID: 11823 RVA: 0x00150AA2 File Offset: 0x0014ECA2
		[o_oo_oOo__(1.0)]
		[Description("可将常见值设置在列表项目中，输入的时候会自动出现一个下拉列表框，供用户选择，不同的值之间用符号|隔开，例如：博士|硕士|本科")]
		[Category("列表项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[DisplayName("自定义项目")]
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

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x00150AB0 File Offset: 0x0014ECB0
		// (set) Token: 0x06002E31 RID: 11825 RVA: 0x00150ABD File Offset: 0x0014ECBD
		[TypeConverter(typeof(Oo00))]
		[DisplayName("显示列")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(false)]
		[Category("列表项目")]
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

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x00150AEF File Offset: 0x0014ECEF
		// (set) Token: 0x06002E33 RID: 11827 RVA: 0x00150AFC File Offset: 0x0014ECFC
		[o_oo_oOo__(4.0)]
		[MergableProperty(false)]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[DisplayName("取值列")]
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

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x00150B2E File Offset: 0x0014ED2E
		// (set) Token: 0x06002E35 RID: 11829 RVA: 0x00150B3B File Offset: 0x0014ED3B
		[Category("目录树列表")]
		[DisplayName("目录树文件")]
		[Editor(typeof(O0o_OoO_o), typeof(UITypeEditor))]
		[o_o_o___("目录树文件(*.foxtr)|*.foxtr")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x00150B49 File Offset: 0x0014ED49
		// (set) Token: 0x06002E37 RID: 11831 RVA: 0x00150B56 File Offset: 0x0014ED56
		[o_oo_oOo__(2.0)]
		[Description("根据此表数据生成目录树")]
		[TypeConverter(typeof(o0_oO__O0__))]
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

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x00150B64 File Offset: 0x0014ED64
		// (set) Token: 0x06002E39 RID: 11833 RVA: 0x00150B71 File Offset: 0x0014ED71
		[o_oo_oOo__(3.0)]
		[Category("目录树列表")]
		[Description("指定用于生成目录树的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
		[DisplayName("目录树列")]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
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

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x00150B7F File Offset: 0x0014ED7F
		// (set) Token: 0x06002E3B RID: 11835 RVA: 0x00150B8C File Offset: 0x0014ED8C
		[o_oo_oOo__(4.0)]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[Category("目录树列表")]
		[DisplayName("数据来源列")]
		[Description("指定用于提交数据的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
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

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x00150B9A File Offset: 0x0014ED9A
		// (set) Token: 0x06002E3D RID: 11837 RVA: 0x00150BA7 File Offset: 0x0014EDA7
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[Category("目录树列表")]
		[DisplayName("数据接收列")]
		[Description("指定用于接收数据的列，不同的列用符号\"|\"隔开，例如: 产品|客户")]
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

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x00150BB5 File Offset: 0x0014EDB5
		// (set) Token: 0x06002E3F RID: 11839 RVA: 0x00150BC2 File Offset: 0x0014EDC2
		[o_oo_oOo__(5.1)]
		[DisplayName("过滤条件")]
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

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x00150BD0 File Offset: 0x0014EDD0
		// (set) Token: 0x06002E41 RID: 11841 RVA: 0x00150BDD File Offset: 0x0014EDDD
		[ooOO_0o__oO(true)]
		[Category("目录树列表")]
		[DisplayName("目录树宽度")]
		[DefaultValue(0)]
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

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x00150BEB File Offset: 0x0014EDEB
		// (set) Token: 0x06002E43 RID: 11843 RVA: 0x00150BF8 File Offset: 0x0014EDF8
		[DefaultValue(0)]
		[DisplayName("目录树高度")]
		[ooOO_0o__oO(true)]
		[Category("目录树列表")]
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

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x00150C06 File Offset: 0x0014EE06
		// (set) Token: 0x06002E45 RID: 11845 RVA: 0x00150C13 File Offset: 0x0014EE13
		[DefaultValue('\\')]
		[Category("目录树列表")]
		[DisplayName("路径分割符")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x00150C21 File Offset: 0x0014EE21
		// (set) Token: 0x06002E47 RID: 11847 RVA: 0x00150C2E File Offset: 0x0014EE2E
		[Category("目录树列表")]
		[o_oo_oOo__(9.0)]
		[DefaultValue(false)]
		[DisplayName("分割内容")]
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

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x00150C3C File Offset: 0x0014EE3C
		// (set) Token: 0x06002E49 RID: 11849 RVA: 0x00150C49 File Offset: 0x0014EE49
		[o_oo_oOo__(10.0)]
		[DefaultValue('|')]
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

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x00150C57 File Offset: 0x0014EE57
		// (set) Token: 0x06002E4B RID: 11851 RVA: 0x00150C64 File Offset: 0x0014EE64
		[o_oo_oOo__(2.0)]
		[Category("列表项目")]
		[Description("候选项目来源表")]
		[TypeConverter(typeof(o0_oO__O0__))]
		[MergableProperty(false)]
		[DisplayName("数据表")]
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

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x00150D46 File Offset: 0x0014EF46
		// (set) Token: 0x06002E4D RID: 11853 RVA: 0x00150D53 File Offset: 0x0014EF53
		[o_oo_oOo__(5.0)]
		[MergableProperty(false)]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[DisplayName("过滤条件")]
		[Category("列表项目")]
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

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x00150D61 File Offset: 0x0014EF61
		// (set) Token: 0x06002E4F RID: 11855 RVA: 0x00150D6E File Offset: 0x0014EF6E
		[o_oo_oOo__(5.1)]
		[MergableProperty(false)]
		[Description("用于设置下拉列表行的排序方式！")]
		[DisplayName("排序方式")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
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

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x00150D7C File Offset: 0x0014EF7C
		// (set) Token: 0x06002E51 RID: 11857 RVA: 0x00150D89 File Offset: 0x0014EF89
		[Description("是否分多列显示项目。")]
		[DisplayName("多列显示")]
		[MergableProperty(false)]
		[Category("列表项目")]
		[o_oo_oOo__(7.0)]
		[DefaultValue(false)]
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

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x00150D97 File Offset: 0x0014EF97
		// (set) Token: 0x06002E53 RID: 11859 RVA: 0x00150DA4 File Offset: 0x0014EFA4
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(false)]
		[DefaultValue(0)]
		[o_oo_oOo__(8.0)]
		[DisplayName("每列宽度")]
		[Category("列表项目")]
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

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x00150DB2 File Offset: 0x0014EFB2
		// (set) Token: 0x06002E55 RID: 11861 RVA: 0x00150DBF File Offset: 0x0014EFBF
		[MergableProperty(false)]
		[Description("指定下拉列表的宽度，设为0使用默认宽度")]
		[o_oo_oOo__(10.0)]
		[DefaultValue(0)]
		[DisplayName("下拉宽度")]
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

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x00150DDA File Offset: 0x0014EFDA
		// (set) Token: 0x06002E57 RID: 11863 RVA: 0x00150DE7 File Offset: 0x0014EFE7
		[o_oo_oOo__(11.0)]
		[DefaultValue(0)]
		[Category("列表项目")]
		[MergableProperty(false)]
		[DisplayName("下拉高度")]
		[Description("指定下拉列表的高度，设为0使用默认高度")]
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

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00150E02 File Offset: 0x0014F002
		// (set) Token: 0x06002E59 RID: 11865 RVA: 0x00150E0F File Offset: 0x0014F00F
		[DisplayName("最多显示项目数")]
		[DefaultValue(11)]
		[MergableProperty(false)]
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示")]
		[Category("列表项目")]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x00150E26 File Offset: 0x0014F026
		// (set) Token: 0x06002E5B RID: 11867 RVA: 0x00150E33 File Offset: 0x0014F033
		[Description("列表项目间距，单位为像素")]
		[Category("列表项目")]
		[o_oo_oOo__(13.0)]
		[DefaultValue(6)]
		[DisplayName("项目间距")]
		[MergableProperty(true)]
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

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x00150E41 File Offset: 0x0014F041
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x00150E4E File Offset: 0x0014F04E
		[o_oo_oOo__(7.0)]
		[DisplayName("数据字典")]
		[DefaultValue(0)]
		[Category("字典")]
		[Description("通过数据字典，可将数据显示为描述性的文本。")]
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

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x00150E5C File Offset: 0x0014F05C
		// (set) Token: 0x06002E5F RID: 11871 RVA: 0x00150E69 File Offset: 0x0014F069
		[Category("字典")]
		[DefaultValue(0)]
		[DisplayName("图形字典")]
		[Description("通过图片字典，可将数据显示为图形")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x00150E77 File Offset: 0x0014F077
		// (set) Token: 0x06002E61 RID: 11873 RVA: 0x00150E84 File Offset: 0x0014F084
		[Description("如果设置了图形字典，在单元格中是同时显示文字和图形，还是仅仅显示图形。")]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x00150E92 File Offset: 0x0014F092
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x00150E9F File Offset: 0x0014F09F
		[Browsable(false)]
		[DefaultValue("")]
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

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x00150EAD File Offset: 0x0014F0AD
		// (set) Token: 0x06002E65 RID: 11877 RVA: 0x00150EBA File Offset: 0x0014F0BA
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

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x00150EC8 File Offset: 0x0014F0C8
		// (set) Token: 0x06002E67 RID: 11879 RVA: 0x00150ED5 File Offset: 0x0014F0D5
		[Browsable(false)]
		[DefaultValue("")]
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

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x00150EE3 File Offset: 0x0014F0E3
		// (set) Token: 0x06002E69 RID: 11881 RVA: 0x00150EF0 File Offset: 0x0014F0F0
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

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002E6A RID: 11882 RVA: 0x00150EFE File Offset: 0x0014F0FE
		// (set) Token: 0x06002E6B RID: 11883 RVA: 0x00150F0B File Offset: 0x0014F10B
		[Browsable(false)]
		[DefaultValue("")]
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

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x00150F19 File Offset: 0x0014F119
		// (set) Token: 0x06002E6D RID: 11885 RVA: 0x00150F26 File Offset: 0x0014F126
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

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002E6E RID: 11886 RVA: 0x00150F34 File Offset: 0x0014F134
		// (set) Token: 0x06002E6F RID: 11887 RVA: 0x00150F41 File Offset: 0x0014F141
		[DefaultValue("")]
		[Browsable(false)]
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

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x00150F4F File Offset: 0x0014F14F
		// (set) Token: 0x06002E71 RID: 11889 RVA: 0x00150F5C File Offset: 0x0014F15C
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x00150F6A File Offset: 0x0014F16A
		// (set) Token: 0x06002E73 RID: 11891 RVA: 0x00150F77 File Offset: 0x0014F177
		[Browsable(false)]
		[DefaultValue("")]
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

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x00150F85 File Offset: 0x0014F185
		// (set) Token: 0x06002E75 RID: 11893 RVA: 0x00150F92 File Offset: 0x0014F192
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

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x00150FA0 File Offset: 0x0014F1A0
		// (set) Token: 0x06002E77 RID: 11895 RVA: 0x00150FAD File Offset: 0x0014F1AD
		[Browsable(false)]
		[DefaultValue(0)]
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

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00150FBB File Offset: 0x0014F1BB
		// (set) Token: 0x06002E79 RID: 11897 RVA: 0x00150FC8 File Offset: 0x0014F1C8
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

		// Token: 0x06002E7A RID: 11898 RVA: 0x00150FD8 File Offset: 0x0014F1D8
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

		// Token: 0x0400128A RID: 4746
		internal DataCol <<EMPTY_NAME>>;

		// Token: 0x0400128B RID: 4747
		private string <<EMPTY_NAME>>;
	}
}
