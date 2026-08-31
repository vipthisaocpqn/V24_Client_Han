using System;
using System.Net.Sockets;
using System.Text;

namespace RxjhServer.bbg;

public class ClientConnection : SockClienT
{
	public ClientConnection(Socket sock, RemoveClientDelegateE rcd)
		: base(sock, rcd)
	{
	}

	public override void ProcessDataReceived(byte[] data, int length)
	{
		int num = 0;
		if (170 != data[0] || 136 != data[1])
		{
			return;
		}
		byte[] array = new byte[4];
		Buffer.BlockCopy(data, 2, array, 0, 4);
		int num2 = BitConverter.ToInt32(array, 0);
		if (length < num2 + 6)
		{
			return;
		}
		while (true)
		{
			if (World.jlMsg == 1)
			{
				Form1.WriteLine(0, "ProcessDataReceived");
			}
			byte[] array2 = new byte[num2];
			Buffer.BlockCopy(data, num + 6, array2, 0, num2);
			num += num2 + 6;
			DataReceived(array2, num2);
			if (num < length && data[num] == 170 && data[num + 1] == 136)
			{
				Buffer.BlockCopy(data, num + 2, array, 0, 4);
				num2 = BitConverter.ToInt16(array, 0);
				continue;
			}
			break;
		}
	}

	public void DataReceived(byte[] data, int length)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "ProcessDataReceived()");
		}
		try
		{
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = data[i];
			}
			string @string = Encoding.Default.GetString(array);
			string str = "-1";
			string[] array2 = @string.Split(',');
			string text = array2[0];
			char c;
			if (text != null)
			{
				switch (text.Length)
				{
				case 4:
					break;
				case 6:
					goto IL_02f5;
				case 8:
					goto IL_0390;
				default:
					goto IL_0636;
				}
				c = text[0];
				if (c != '2')
				{
					if (c == '3' && text == "3购买3")
					{
						Players players = World.检查玩家(array2[1]);
						if (int.Parse(array2[4]) >= 0 && int.Parse(array2[3]) >= 1)
						{
							百宝阁类 value;
							if (players == null)
							{
								str = "-1";
							}
							else if (World.百宝阁属性物品类list.TryGetValue(int.Parse(array2[2]), out value))
							{
								str = players.百宝阁买卖东西(int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), value.MAGIC0, value.MAGIC1, value.MAGIC2, value.MAGIC3, value.MAGIC4, value.中级魂, value.觉醒, value.进化, value.绑定, value.使用天数);
							}
						}
						else
						{
							str = "-1";
							players.Dispose();
						}
						goto IL_0382;
					}
				}
				else if (text == "2查询2")
				{
					Players players2 = World.检查玩家(array2[1]);
					if (players2 == null)
					{
						str = "-1";
					}
					else
					{
						players2.查百宝阁元宝数();
						str = players2.FLD_RXPIONT + "," + players2.FLD_RXPIONTX + "," + players2.得到包裹空位数() + "," + players2.ID_KhuVucNhanVat;
					}
					goto IL_0382;
				}
			}
			goto IL_0636;
			IL_0382:
			Sendd(str);
			return;
			IL_033e:
			if (!(text == "5删除寄售5"))
			{
				goto IL_0636;
			}
			Players players3 = World.检查玩家(array2[1]);
			str = ((players3 != null) ? players3.百宝阁取消寄售(int.Parse(array2[2])) : "-1");
			goto IL_0382;
			IL_0642:
			if (!(text == "1用户登陆1"))
			{
				goto IL_0636;
			}
			str = ((World.检查玩家(array2[1]) != null) ? "登陆成功" : "登陆失败");
			goto IL_0382;
			IL_0390:
			c = text[1];
			if ((uint)c <= 49u)
			{
				if (c != '0')
				{
					if (c == '1' && text == "11我的寄售11")
					{
						str = World.检查玩家(array2[1]).UserName;
						goto IL_0382;
					}
				}
				else if (text == "10寄售购买10")
				{
					str = World.检查玩家(array2[1]).百宝阁寄售买卖(int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]));
					goto IL_0382;
				}
			}
			else if (c != '查')
			{
				if (c == '领' && text == "9领取累充礼包9")
				{
					Players players4 = World.检查玩家(array2[1]);
					str = ((players4 == null) ? "-1" : ((players4 != null) ? players4.领取累充礼包(int.Parse(array2[2])) : "-1"));
					goto IL_0382;
				}
			}
			else if (text == "4查询累充数据4")
			{
				Players players5 = World.检查玩家(array2[1]);
				if (World.检查玩家(array2[1]) == null)
				{
					str = "-1";
				}
				else
				{
					players5.查累充数据();
					str = players5.NapTichLuy.ToString();
				}
				goto IL_0382;
			}
			goto IL_0636;
			IL_0514:
			if (!(text == "8查询坐标8"))
			{
				goto IL_0636;
			}
			Players players6 = World.检查玩家(array2[1]);
			if (players6 == null)
			{
				str = "-1";
			}
			else
			{
				string text2 = "";
				foreach (坐标Class item in World.移动)
				{
					if (item.Rxjh_Map == players6.NhanVatToaDo_BanDo)
					{
						text2 = item.Rxjh_name;
					}
				}
				str = text2 + "," + (int)players6.NhanVatToaDo_X + "," + (int)players6.NhanVatToaDo_Y + "," + players6.Player_Money + "," + players6.NhanVatToaDo_BanDo;
			}
			goto IL_0382;
			IL_02f5:
			switch (text[0])
			{
			case '7':
				break;
			case '5':
				goto IL_033e;
			case '8':
				goto IL_0514;
			default:
				goto IL_0636;
			case '1':
				goto IL_0642;
			}
			if (!(text == "7地图传送7"))
			{
				goto IL_0636;
			}
			Players players7 = World.检查玩家(array2[1]);
			str = ((players7 != null) ? players7.地图传送(int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4])) : "-1");
			goto IL_0382;
			IL_0636:
			str = "-1";
			goto IL_0382;
		}
		catch (Exception)
		{
			Dispose();
		}
	}
}
