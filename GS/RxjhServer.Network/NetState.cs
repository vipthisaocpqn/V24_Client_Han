using System;
using System.Collections.Generic;
using System.Timers;
using HPSocket;
using RxjhServer.HelperTools;

namespace RxjhServer.Network;

public class NetState : IDisposable
{
	public PacketEncrypt m_ep;

	public byte[] g_cur_key = new byte[8] { 54, 50, 51, 203, 80, 71, 40, 233 };

	public DateTime 登陆sj = DateTime.Now;

	public DateTime Ljtime = DateTime.Now;

	public bool 在线;

	public bool 登陆;

	public bool 换线中;

	private ClientInfo CInfo;

	public bool 版本验证;

	// V25 Korea client (handshake 0x055F). Ảnh hưởng layout frame GS→C:
	// V25 nhận job 14 (0x0E) trực tiếp trong 0x0011 (bằng chứng session A remote
	// frame 8 gửi 0x0E và client render OK), khác V24 phải map sang job khác.
	public bool LaV25;

	// Giới hạn số C0 dump toàn bộ trong một kết nối để có bằng chứng login
	// nhưng không biến log thành dump vô hạn khi nhân vật đang đánh quái.
	private int _v25C0FullDumpCount;

	// Giới hạn full dump cho các frame lớn của giai đoạn khởi tạo. 0x0011 là
	// danh sách nhân vật (thường 3491B mỗi record), còn 0x0080 là world-state
	// (có thể hơn 20KB). Chỉ dump một số frame đầu trong mỗi connection để đủ
	// đối chiếu byte mà không làm phình log khi server phát lại state.
	private int _v25InitFullDumpCount;

	// Giới hạn full dump chiều client -> GS trong một kết nối. Head/opcode/length
	// vẫn được ghi cho mọi frame; full hex ưu tiên handshake, login, inventory,
	// equipment và NPC request để không làm phình log combat.
	private int _v25RxFullDumpCount;

	// Monotonic evidence sequence per connection.  This is diagnostic only and
	// lets a later log parser reconstruct the order of build/filter/socket events
	// even when several worker threads write to the same text log.
	private long _v25EvidenceSequence;

	private Players _Player;

	private bool _挂机;

	public ByteQueue m_Buffer;

	private bool m_Running;

	private System.Timers.Timer 自动断开;

	private bool _假人;

	private bool _云挂机;

	private string _绑定帐号 = string.Empty;

	public Players Player
	{
		get
		{
			return _Player;
		}
		set
		{
			_Player = value;
		}
	}

	public string 绑定帐号
	{
		get
		{
			return _绑定帐号;
		}
		set
		{
			_绑定帐号 = value;
		}
	}

	public bool 挂机
	{
		get
		{
			return _挂机;
		}
		set
		{
			_挂机 = value;
		}
	}

	public bool 假人
	{
		get
		{
			return _假人;
		}
		set
		{
			_假人 = value;
		}
	}

	public bool 云挂机
	{
		get
		{
			return _云挂机;
		}
		set
		{
			_云挂机 = value;
		}
	}

	private ByteQueue mBuffer => m_Buffer;

	public bool Running
	{
		get
		{
			return m_Running;
		}
		set
		{
			m_Running = value;
		}
	}

	public IntPtr ConnId
	{
		get
		{
			return CInfo.ConnId;
		}
		set
		{
			CInfo.ConnId = value;
		}
	}

	public int WorldId
	{
		get
		{
			return CInfo.WorldId;
		}
		set
		{
			CInfo.WorldId = value;
		}
	}

	private void Decrypta1(ref byte[] buff)
	{
		byte b = 0;
		for (int i = 0; i < buff.Length - 7; i++)
		{
			byte b2 = buff[5 + i];
			buff[5 + i] = (byte)(buff[5 + i] ^ g_cur_key[i % 8] ^ b);
			b = b2;
		}
	}

	public override string ToString()
	{
		return CInfo.IpAddress;
	}

	public void delWorldIdd()
	{
		try
		{
			World.list.TryRemove(CInfo.WorldId, out var _);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "delWorldIdd()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	public NetState(ClientInfo Ci)
	{
		try
		{
			CInfo = Ci;
			Ljtime = DateTime.Now;
			挂机 = false;
			假人 = false;
			云挂机 = false;
			m_Buffer = new ByteQueue();
			m_Running = false;
			if (!InList(CInfo.WorldId))
			{
				World.list.TryAdd(CInfo.WorldId, this);
			}
			else
			{
				Form1.WriteLine(3, CInfo.WorldId + " 断开卡号连接 " + CInfo.IpAddress + ":" + CInfo.Port);
				CInfo.Server.Disconnect(CInfo.ConnId);
			}
			m_ep = new PacketEncrypt();
			Player = new Players(this);
			自动断开 = new System.Timers.Timer(World.版本验证时间);
			自动断开.Elapsed += 自动断开事件;
			自动断开.AutoReset = true;
			自动断开.Enabled = true;
			Form1.WriteLine(3, "连接 连接ID[" + CInfo.ConnId.ToInt32() + "]-全服ID[" + CInfo.WorldId + "]-IP地址[" + CInfo.IpAddress + ":" + CInfo.Port + "]");
		}
		catch (Exception ex)
		{
			CInfo.Server.Disconnect(CInfo.ConnId);
			Form1.WriteLine(3, CInfo.WorldId + " 初始化客户端连接出错 " + CInfo.IpAddress + ":" + CInfo.Port + "|" + ex.Message);
		}
	}

	private bool InList(int key)
	{
		NetState value;
		return World.list.TryGetValue(key, out value);
	}

	private void 自动断开事件(object source, ElapsedEventArgs e)
	{
		if (!版本验证)
		{
			Form1.WriteLine(1, CInfo.WorldId + " 自动断开事件 " + ToString());
			Dispose(flush: true);
		}
		if (自动断开 != null)
		{
			自动断开.Enabled = false;
			自动断开.Close();
			自动断开.Dispose();
			自动断开 = null;
		}
	}

	public void Start()
	{
		if (Player != null)
		{
			m_Running = true;
			reflashClient();
		}
	}

	private void reflashClient()
	{
		ClientInfo clientInfo = new ClientInfo();
		clientInfo.ConnId = CInfo.ConnId;
		clientInfo.IpAddress = CInfo.IpAddress;
		clientInfo.Port = CInfo.Port;
		clientInfo.Server = CInfo.Server;
		clientInfo.WorldId = CInfo.WorldId;
		clientInfo.Client = this;
		CInfo.Server.SetExtra(CInfo.ConnId, clientInfo);
	}

	public void SendPak(发包类 pak, int id, int wordid)
	{
		try
		{
			// The first field of a V25 compressed/normal inner packet is the
			// recipient entity (wordId).  NPC movement/HP/death updates call this
			// legacy path with the real FLD_INDEX, so translate it for this client;
			// character world IDs continue to pass through unchanged.
			int wireWordId = wordid;
			if (LaV25 && Player != null && wordid >= 10000 &&
				MapClass.GetNpc(Player.NhanVatToaDo_BanDo, wordid) != null)
			{
				wireWordId = Player.GetV25NpcWireId(wordid);
			}
			byte[] array = pak.ToArray2(id, wireWordId);
			byte[] array2 = new byte[array.Length + 15];
			array2[0] = 170;
			array2[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(array.Length + 9), 0, array2, 2, 2);
			Buffer.BlockCopy(array, 0, array2, 4, array.Length);
			array2[array2.Length - 2] = 85;
			array2[array2.Length - 1] = 170;
			// V25 inventory evidence: 28928 = 0x7100. Ghi kích thước trước
			// khi Send() có thể lọc/đóng lại frame, để đối chiếu 96 x 92 byte.
			if (LaV25 && id == 28928)
			{
				Form1.WriteLine(7, "V25PAK|id=0x" + id.ToString("X4") + "|wordId=" + wordid + "|payloadLen=" + array.Length + "|fullLen=" + array2.Length + "|head=" + V25HexPrefix(array2, 48) + "|fullHex=" + Converter.ToString(array2));
			}
			Send(array2, array2.Length);
		}
		catch (Exception)
		{
		}
	}

	public void Send多包(byte[] toSendBuff, int len)
	{
		int num = BitConverter.ToInt16(toSendBuff, 8);
		// V25 forensic transport marker: the legacy equipment builder uses this
		// path for a plain 0x00A0 frame. Keep the caller-level fact separate from
		// V25DROP (which is emitted later by Send) so the audit proves both that the
		// builder ran and whether the whitelist allowed the resulting opcode.
		if (LaV25 && toSendBuff != null && toSendBuff.Length >= 10)
		{
			ushort sourceOp = BitConverter.ToUInt16(toSendBuff, 6);
			if (IsV25EvidenceOpcode(sourceOp))
			{
				Form1.WriteLine(7, "V25MULTI|src=SendMulti|op=0x" + sourceOp.ToString("X4") + "|inputLen=" + toSendBuff.Length + "|requestedLen=" + len + "|innerDeclared=" + num + "|head=" + V25HexPrefix(toSendBuff, 64) + "|fullHex=" + ((sourceOp == 0x00A0 || sourceOp == 0x0071 || sourceOp == 0x0064) ? Converter.ToString(toSendBuff) : ""));
			}
		}
		byte[] array = new byte[num + 6];
		Buffer.BlockCopy(toSendBuff, 4, array, 0, array.Length);
		Send多包加密(array, array.Length, 1);
	}

	private void Send多包加密(byte[] toSendBuff, int length, int xl)
	{
		try
		{
			byte[] array = new byte[toSendBuff.Length + 15];
			array[0] = 170;
			array[1] = 85;
			Buffer.BlockCopy(BitConverter.GetBytes(toSendBuff.Length + 9), 0, array, 2, 2);
			Buffer.BlockCopy(toSendBuff, 0, array, 4, toSendBuff.Length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
			Send(array, array.Length);
		}
		catch (Exception ex)
		{
			logo.FileTxtLog("包数据" + Converter.ToString(toSendBuff));
			Form1.WriteLine(1, "Send()_Send多包加密发送错误" + WorldId + "|" + ex.Message + $"\r\nlength={length}, xl={xl}, toSendBuff={Converter.ToString(toSendBuff)}\r\n{ex.StackTrace}");
			Form1.WriteLine(1, "Send()_Send多包加密发送错误" + WorldId + "|" + ex.Message);
		}
	}

	public void Send单包封装发送(byte[] toSendBuff, int length)
	{
		byte[] array = new byte[length + 15];
		array[0] = 170;
		array[1] = 85;
		Buffer.BlockCopy(BitConverter.GetBytes(length + 9), 0, array, 2, 2);
		Buffer.BlockCopy(toSendBuff, 0, array, 5, length);
		array[array.Length - 2] = 85;
		array[array.Length - 1] = 170;
		Send(array, array.Length);
	}

	public void Send单包(byte[] toSendBuff, int len)
	{
		byte[] array = new byte[BitConverter.ToInt16(toSendBuff, 9) + 7];
		Buffer.BlockCopy(toSendBuff, 5, array, 0, array.Length);
		Send单包封装发送(array, array.Length);
	}

	public void SendFullPacket_V22(byte[] fullPacket)
	{
		// TX wire log — MỌI packet ra (LogPak): hex đầy đủ để đối chiếu client
		LogV25WireEvidence("SendFullPacket_V22", fullPacket);
		if (World.LogPak == 1 && fullPacket != null && fullPacket.Length >= 8 &&
			(World.V25HighFrequencyTrace == 1 || fullPacket.Length < 10 || !IsV25HighFrequencyOpcode(BitConverter.ToUInt16(fullPacket, 8))))
		{
			Form1.WriteLine(7, "TXFULL|" + fullPacket.Length + "B|" + Converter.ToString(fullPacket));
		}
		CInfo.Server.Send(CInfo.ConnId, fullPacket, fullPacket.Length);
	}

	/// <summary>
	/// Sends several already-built V22 frames as one TCP write while preserving
	/// their order.  HPSocket can dispatch two consecutive Send calls from
	/// different worker paths in the opposite order; V25 character relog is
	/// order-sensitive (0x0057 must precede 0x0063).  Coalescing the frames
	/// removes that race without changing the V24 path.
	/// </summary>
	public void SendFullPackets_V22InOrder(params byte[][] fullPackets)
	{
		if (fullPackets == null || fullPackets.Length == 0)
		{
			return;
		}
		try
		{
			List<byte[]> wirePackets = new List<byte[]>();
			int totalLength = 0;
			for (int i = 0; i < fullPackets.Length; i++)
			{
				byte[] source = fullPackets[i];
				if (source == null || source.Length < 8)
				{
					continue;
				}
				LogV25WireEvidence("SendFullPackets_V22InOrder", source);
				if (World.LogPak == 1 && source.Length >= 8)
				{
					Form1.WriteLine(7, "TXFULL|" + source.Length + "B|" + Converter.ToString(source));
				}
				byte[] wire = new byte[source.Length + 2];
				Buffer.BlockCopy(source, 0, wire, 0, 6);
				Buffer.BlockCopy(source, 6, wire, 8, source.Length - 6);
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)(wire.Length - 6)), 0, wire, 2, 2);
				wirePackets.Add(wire);
				totalLength += wire.Length;
			}
			if (wirePackets.Count == 0)
			{
				return;
			}
			byte[] combined = new byte[totalLength];
			int offset = 0;
			for (int i = 0; i < wirePackets.Count; i++)
			{
				Buffer.BlockCopy(wirePackets[i], 0, combined, offset, wirePackets[i].Length);
				offset += wirePackets[i].Length;
			}
			Form1.WriteLine(7, "V25SEND_BATCH|frameCount=" + wirePackets.Count + "|wireLen=" + combined.Length + "|order=0x0057,0x0063");
			CInfo.Server.Send(CInfo.ConnId, combined, combined.Length);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25_SEND_BATCH_ERROR|message=" + ex.Message);
		}
	}

	// V25 Korea client chỉ nhận được các opcode mà server HKFree thật gửi.
	// Whitelist cũ (21 op, không có 00A0/0064) đã chặn toàn bộ equip/char-init:
	// bản reassembly V25_WIRE_FRAMES.csv (5.883 frame GS→C từ 12 phiên remote)
	// cho thấy remote gửi 49 opcodes, gồm 00A0 3838B (đ equip đã mặc) và
	// 0064 467B (char-init) — cả hai đều bị V25DROP ở mọi phiên login, khiến
	// client không bao giờ nhận dữ liệu trang bị → kẹt Loading sau Character
	// Select. Danh sách nền này = 49 opcode có bằng chứng wire remote; ba
	// opcode death/revive (0088/1721/1723) được bổ sung từ phiên chết 2026-09-15.
	// Ngoài 49 opcode outer trong capture, combat của source phát trực tiếp
	// 000A/000C; remote capture cho thấy chính hai opcode này nằm bên trong
	// các frame 00C0. Nếu chặn chúng, client nhận click/attack nhưng không nhận
	// kết quả sát thương và trạng thái mục tiêu.
	// 0022 là đường cập nhật/tiêu hao item legacy mà V25 local đã chứng minh
	// đang phát ra sau khi dùng các item trạng thái (V25DROP trước đây chặn nó).
	// Giữ opcode này trong whitelist để client nhận delta túi; packet 003B
	// vẫn là đường phản hồi potion đã được đối chiếu trực tiếp với remote.
	private static readonly ushort[] V25AllowedOpcodes = new ushort[]
	{
		0x0002, 0x0004, 0x0006, 0x000A, 0x000C, 0x000D, 0x0011, 0x0015, 0x001B, 0x0020, 0x0022, 0x0023,
		0x0039, 0x003B, 0x003D, 0x0057, 0x0063, 0x0064, 0x0066, 0x0067, 0x0068, 0x0069, 0x006A,
		0x006B, 0x006C, 0x0071, 0x0074, 0x0076, 0x0077, 0x0079, 0x007C, 0x0080,
		0x0081, 0x0087, 0x0088, 0x008B, 0x0091, 0x0093, 0x009E, 0x00A0, 0x00B2, 0x00C0,
		0x0143, 0x0169, 0x0212, 0x0512, 0x053D, 0x0560, 0x0D00, 0x100B, 0x1059,
		0x1089, 0x108A, 0x1540, 0x1721, 0x1723, 0x1741, 0x177C, 0x18D2, 0x2015
	};

	private static bool IsV25EvidenceOpcode(ushort op)
	{
		return op == 0x0011 || op == 0x0022 || op == 0x0046 || op == 0x0064 || op == 0x0066 || op == 0x0069 || op == 0x006A || op == 0x006B || op == 0x0071 || op == 0x0080 || op == 0x0088 || op == 0x00A0 || op == 0x00B2 || op == 0x00C0 || op == 0x0212 || op == 0x100B || op == 0x1059 || op == 0x1721 || op == 0x1723;
	}

	private bool ShouldV25FullDump(ushort op, int packetLength)
	{
		if (!IsV25EvidenceOpcode(op) || packetLength <= 0 || packetLength > 65536)
		{
			return false;
		}
		if (op == 0x00C0)
		{
			if (_v25C0FullDumpCount >= 64)
			{
				return false;
			}
			_v25C0FullDumpCount++;
			return true;
		}
		if (op == 0x0011 || op == 0x0080)
		{
			if (_v25InitFullDumpCount >= 16)
			{
				return false;
			}
			_v25InitFullDumpCount++;
			return true;
		}
		return op == 0x0064 || op == 0x0071 || op == 0x0088 || op == 0x00A0 || op == 0x1721 || op == 0x1723;
	}

	private static string V25HexPrefix(byte[] data, int maxBytes)
	{
		if (data == null || data.Length == 0)
		{
			return "";
		}
		int count = Math.Min(maxBytes, data.Length);
		byte[] prefix = new byte[count];
		Buffer.BlockCopy(data, 0, prefix, 0, count);
		return Converter.ToString(prefix);
	}

	private static bool IsV25HighFrequencyOpcode(ushort op)
	{
		return op == 0x000A || op == 0x000C || op == 0x0069 || op == 0x0074 || op == 0x00C0;
	}

	private void LogV25WireEvidence(string source, byte[] packet)
	{
		if (!LaV25 || packet == null || packet.Length < 10)
		{
			return;
		}
		try
		{
			long evidenceSeq = ++_v25EvidenceSequence;
			string evidenceTime = DateTime.Now.ToString("O");
			ushort op = BitConverter.ToUInt16(packet, 8);
			if (Player != null)
			{
				Player.LogV25InitWirePacket(packet, op, source);
			}
			if (!IsV25EvidenceOpcode(op))
			{
				return;
			}
			int declaredBE = packet.Length >= 4 ? ((packet[2] << 8) | packet[3]) : -1;
			int declaredLE = packet.Length >= 4 ? BitConverter.ToUInt16(packet, 2) : -1;
			bool sizeMatchBE = declaredBE >= 0 && declaredBE + 6 == packet.Length;
			bool sizeMatchLE = declaredLE >= 0 && declaredLE + 6 == packet.Length;
			string lengthEncoding = sizeMatchBE ? "BE" : (sizeMatchLE ? "LE" : "UNKNOWN");
			int declared = sizeMatchBE ? declaredBE : (sizeMatchLE ? declaredLE : declaredBE);
			// Full dump có giới hạn cho frame khởi tạo lớn (0011/0080), C0 và
			// các frame nhỏ đã được dùng làm vector đối chiếu.
			bool fullEvidence = ShouldV25FullDump(op, packet.Length);
			string fullHex = fullEvidence ? Converter.ToString(packet) : "";
			Form1.WriteLine(7, "V25WIRE|seq=" + evidenceSeq + "|time=" + evidenceTime + "|src=" + source + "|op=0x" + op.ToString("X4") + "|actualLen=" + packet.Length + "|declaredLen=" + declared + "|declaredBE=" + declaredBE + "|declaredLE=" + declaredLE + "|lengthEncoding=" + lengthEncoding + "|sizeMatchBE=" + (sizeMatchBE ? "1" : "0") + "|sizeMatchLE=" + (sizeMatchLE ? "1" : "0") + "|head=" + V25HexPrefix(packet, 64) + "|fullHex=" + fullHex);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25WIRE_ERROR|src=" + source + "|message=" + ex.Message);
		}
	}

	// Decision log for the normal Send() path. Send() is also used by the legacy
	// equipment builder, so a packet can be accepted or dropped without passing
	// through SendFullPacket_V22. Keep this separate from V25WIRE: it records the
	// whitelist decision itself and therefore proves whether a candidate packet
	// ever reached the socket.
	private void LogV25SendDecision(string source, ushort op, int len, bool allowed, byte[] packet)
	{
		if (!LaV25 || packet == null)
		{
			return;
		}
		if (World.V25HighFrequencyTrace != 1 && IsV25HighFrequencyOpcode(op))
		{
			return;
		}
		try
		{
			long evidenceSeq = ++_v25EvidenceSequence;
			string evidenceTime = DateTime.Now.ToString("O");
			bool fullEvidence = ShouldV25FullDump(op, packet.Length);
			Form1.WriteLine(7, "V25SEND|seq=" + evidenceSeq + "|time=" + evidenceTime + "|src=" + source + "|allowed=" + (allowed ? "1" : "0") + "|op=0x" + op.ToString("X4") + "|actualLen=" + packet.Length + "|requestedLen=" + len + "|head=" + V25HexPrefix(packet, 64) + "|fullHex=" + (fullEvidence ? Converter.ToString(packet) : ""));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25SEND_ERROR|src=" + source + "|op=0x" + op.ToString("X4") + "|message=" + ex.Message);
		}
	}

	private static bool IsV25OpcodeAllowed(ushort op)
	{
		for (int i = 0; i < V25AllowedOpcodes.Length; i++)
		{
			if (V25AllowedOpcodes[i] == op)
			{
				return true;
			}
		}
		return false;
	}

	public void Send(byte[] toSendBuff, int len)
	{
		if (!m_Running)
		{
			return;
		}
		try
		{
			ushort num = BitConverter.ToUInt16(toSendBuff, 8);
			// V25: chặn packet opcode không có trong whitelist trước khi đóng khung.
			// num là payload length; opcode thật nằm tại [6] trong template này
			// (wire [8] sau khi SendFullPakct chèn 2 byte).
			if (LaV25 && toSendBuff.Length >= 8)
			{
				ushort v25Op = BitConverter.ToUInt16(toSendBuff, 6);
				bool v25Allowed = IsV25OpcodeAllowed(v25Op);
				LogV25SendDecision("Send", v25Op, len, v25Allowed, toSendBuff);
				if (!v25Allowed)
				{
					// A dropped frame is the strongest evidence for whitelist-induced
					// loading failure. Keep the complete source bytes for every opcode,
					// not only the earlier 00A0/0064/0071 subset.
					string droppedFullHex = Converter.ToString(toSendBuff);
					Form1.WriteLine(7, "V25DROP|seq=" + (++_v25EvidenceSequence) + "|time=" + DateTime.Now.ToString("O") + "|op=0x" + v25Op.ToString("X4") + "|len=" + len + "|src=Send|head=" + V25HexPrefix(toSendBuff, 64) + "|fullHex=" + droppedFullHex);
					return;
				}
				if (Player != null)
				{
					Player.LogV25InitWirePacket(toSendBuff, v25Op, "Send");
				}
			}
			// V25 shop purchase response 0x0093 carries an eight-byte trailer
			// (the legacy template already contains it after the declared body).
			// The normal Send path sizes the frame from [8..9] (0x0080) and
			// therefore truncates that trailer, producing 142 bytes on the wire.
			// Remote evidence is a 150-byte frame with the same 0x0080 body field
			// plus the trailer.  Preserve V24 and all other opcodes, but emit the
			// complete V25 frame here without a second wrapper.
			if (LaV25 && BitConverter.ToUInt16(toSendBuff, 6) == 0x0093 && num == 0x0080 && toSendBuff.Length >= 148 &&
				toSendBuff[toSendBuff.Length - 2] == 0x55 && toSendBuff[toSendBuff.Length - 1] == 0xAA)
			{
				int extendedLength = toSendBuff.Length + 2;
				byte[] extended = new byte[extendedLength];
				Buffer.BlockCopy(toSendBuff, 0, extended, 0, 6);
				Buffer.BlockCopy(toSendBuff, 6, extended, 8, toSendBuff.Length - 6);
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)(extendedLength - 6)), 0, extended, 2, 2);
				Form1.WriteLine(7, "V25SHOP_WIRE_EXT|op=0x0093|sourceLen=" + toSendBuff.Length +
					"|wireLen=" + extended.Length + "|declared=" + BitConverter.ToUInt16(extended, 2) +
					"|bodyField=" + BitConverter.ToUInt16(extended, 10) + "|trailerBytes=8|fullHex=" + Converter.ToString(extended));
				SendFullPacket_V22(extended);
				return;
			}
			ushort num2 = (ushort)(num + 6);
			byte[] array = new byte[num2 + 6];
			for (int i = 0; 4 + i < toSendBuff.Length && i < num2; i++)
			{
				array[4 + i] = toSendBuff[4 + i];
			}
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)21930), 0, array, 0, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array, 2, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(num), 0, array, 8, 2);
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)43605), 0, array, array.Length - 2, 2);
			SendFullPakct(CInfo.ConnId, array, array.Length);
		}
		catch (Exception)
		{
			try
			{
				// V25: catch branch dựng lại frame từ chiều dài thực — áp cùng whitelist.
				if (LaV25 && toSendBuff.Length >= 8)
				{
					ushort v25OpCatch = BitConverter.ToUInt16(toSendBuff, 6);
					bool v25AllowedCatch = IsV25OpcodeAllowed(v25OpCatch);
					LogV25SendDecision("SendCatch", v25OpCatch, len, v25AllowedCatch, toSendBuff);
					if (!v25AllowedCatch)
					{
						string droppedCatchFullHex = Converter.ToString(toSendBuff);
						Form1.WriteLine(7, "V25DROP|seq=" + (++_v25EvidenceSequence) + "|time=" + DateTime.Now.ToString("O") + "|op=0x" + v25OpCatch.ToString("X4") + "|len=" + len + "|src=SendCatch|head=" + V25HexPrefix(toSendBuff, 64) + "|fullHex=" + droppedCatchFullHex);
						return;
					}
					if (Player != null)
					{
						Player.LogV25InitWirePacket(toSendBuff, v25OpCatch, "SendCatch");
					}
				}
				ushort num3 = (ushort)(toSendBuff.Length - 12);
				ushort num4 = (ushort)(num3 + 6);
				byte[] array2 = new byte[num4 + 6];
				for (int j = 0; 4 + j < toSendBuff.Length && j < num4; j++)
				{
					array2[4 + j] = toSendBuff[4 + j];
				}
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)21930), 0, array2, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(num4), 0, array2, 2, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(num3), 0, array2, 8, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((ushort)43605), 0, array2, array2.Length - 2, 2);
				SendFullPakct(CInfo.ConnId, array2, array2.Length);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "GS存在错包1，已取消发送。" + ex.Message + "。");
				Form1.WriteLine(1, Converter.ToString(toSendBuff) ?? "");
			}
		}
	}

	private void SendFullPakct(IntPtr conneId, byte[] fullPacket, int length)
	{
		try
		{
			// TX wire log (LogPak): định dạng wire GS→Client, hex đầy đủ — debug chuỗi vào game
			if (World.LogPak == 1 && fullPacket != null && fullPacket.Length >= 10)
			{
				int txCmd = BitConverter.ToUInt16(fullPacket, 8);
				if (txCmd <= 20 || txCmd == 5638 || txCmd == 5639 || txCmd == 5688 || txCmd == 5689 || txCmd == 5696 || txCmd == 5697 || txCmd == 8212)
				{
					Form1.WriteLine(7, "TX|" + txCmd + "|" + Converter.ToString(fullPacket));
				}
			}
			byte[] array = new byte[fullPacket.Length + 2];
			Buffer.BlockCopy(fullPacket, 0, array, 0, 6);
			Buffer.BlockCopy(fullPacket, 6, array, 8, fullPacket.Length - 6);
			Buffer.BlockCopy(BitConverter.GetBytes(array.Length - 6), 0, array, 2, 2);
			fullPacket = array;
			length += 2;
			CInfo.Server.Send(conneId, fullPacket, length);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "GS存在错包2，已取消发送。" + ex.Message + "。");
		}
	}

	public void HandleReceive(NetState ns)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "HandleReceive");
		}
		try
		{
			if (mBuffer == null || mBuffer.Length <= 0)
			{
				return;
			}
			ByteQueue byteQueue = new ByteQueue();
			using (new Lock(mBuffer, "HandleReceive"))
			{
				byteQueue.Enqueue(mBuffer.m_Buffer, 0, mBuffer.Length);
				mBuffer.Clear();
			}
			int length = byteQueue.Length;
			// RAW RX log — mọi byte client gửi lên GS (trước cả check AA55) — debug state machine
			if (World.LogPak == 1 && byteQueue.m_Buffer != null && length > 0)
			{
				byte[] rawDump = new byte[Math.Min(length, 128)];
				Buffer.BlockCopy(byteQueue.m_Buffer, 0, rawDump, 0, rawDump.Length);
				Form1.WriteLine(7, "RAWRX|" + length + "B|" + Converter.ToString(rawDump));
			}
			while (length > 0 && Running)
			{
				if (World.jlMsg == 1)
				{
					Form1.WriteLine(0, "HandleReceive");
				}
				if (length <= 4)
				{
					// TCP may deliver only the AA55 prefix or a partial length field.
					// Keep it for the next OnReceive instead of silently discarding it.
					RestoreReceiveRemainder(byteQueue, "partial_header");
					break;
				}
				int num = BitConverter.ToInt16(byteQueue.GetPacketID(), 0);
				if (num <= 0)
				{
					byteQueue.Clear();
					break;
				}
				int num2 = num + 6;
				if (length >= num2)
				{
					byte[] buff = new byte[num2];
					byteQueue.Dequeue(buff, 0, num2);
					length = byteQueue.Length;
					if (170 == buff[0] && 85 == buff[1])
					{
						if (buff[num2 - 2] != 85 || buff[num2 - 1] != 170)
						{
							byteQueue.Clear();
							break;
						}
						if (World.登录器模式 == 1)
						{
							m_ep.Dec(buff);
						}
						else if (World.登录器模式 == 2)
						{
							Decrypta1(ref buff);
						}
						LogV25ReceiveEvidence(buff);
						if (World.Log == 1 || World.LogPak == 1)
						{
							string text = Converter.ToString(buff);
							int num3 = BitConverter.ToInt16(buff, 7);
							byte[] array = new byte[4];
							Buffer.BlockCopy(buff, 5, array, 0, 2);
							int num4 = BitConverter.ToInt32(array, 0);
							Form1.WriteLine(7, num4 + "|" + num3 + "|" + text);
						}
						// V25 FIX 2026-09-18: the client does send 0x0090/action=2 after
						// a successful BUY. Log it before ManagePacket so a future failure
						// can be separated into receive/dispatch loss versus an exception
						// inside the shop close handler. The confirmed runtime path reaches
						// 0x0091/action=2 and resets NPC/shop state.
						if (Player != null && Player.Client != null && Player.Client.LaV25 &&
							buff.Length >= 24 && BitConverter.ToUInt16(buff, 8) == 0x0090)
						{
							int action = BitConverter.ToInt32(buff, 12);
							int shopId = BitConverter.ToInt32(buff, 20);
							if (action == 2)
							{
								Form1.WriteLine(7, "V25CLOSE_TRACE|stage=before_manage|op=0x0090|action=" + action +
									"|shopId=" + shopId + "|rawLen=" + buff.Length +
									"|declared=" + BitConverter.ToUInt16(buff, 2) +
									"|hex=" + Converter.ToString(buff));
							}
						}
						Player.ManagePacket(buff, buff.Length);
						continue;
					}
					byteQueue.Clear();
					break;
				}
				// The declared frame is larger than this TCP segment. The old code
				// broke here after clearing m_Buffer, losing the incomplete frame and
				// shifting every subsequent packet. Requeue the exact remainder.
				RestoreReceiveRemainder(byteQueue, "partial_frame|need=" + num2);
				if (170 != byteQueue.m_Buffer[0] && 85 != byteQueue.m_Buffer[1])
				{
					byteQueue.Clear();
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "HandleReceive()出错" + WorldId + "|" + ToString() + " " + ex);
			CInfo.Server.Disconnect(CInfo.ConnId);
		}
	}

	private void RestoreReceiveRemainder(ByteQueue queue, string reason)
	{
		if (queue == null || queue.Length <= 0 || m_Buffer == null)
		{
			return;
		}
		try
		{
			int remaining = queue.Length;
			byte[] bytes = new byte[remaining];
			queue.Dequeue(bytes, 0, remaining);
			using (new Lock(m_Buffer, "RestoreReceiveRemainder"))
			{
				m_Buffer.Enqueue(bytes, 0, bytes.Length);
			}
			if (LaV25)
			{
				Form1.WriteLine(7, "V25RX_PARTIAL|reason=" + reason + "|requeued=" + remaining + "|conn=" + ConnId.ToInt32());
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "RestoreReceiveRemainder lỗi: " + ex.Message);
		}
	}

	private static bool IsV25ReceiveFullOpcode(ushort op)
	{
		return op == 0x0001 || op == 0x0003 || op == 0x0010 || op == 0x001A || op == 0x003A || op == 0x003B || op == 0x003C || op == 0x003D || op == 0x0074 || op == 0x055F;
	}

	private void LogV25ReceiveEvidence(byte[] packet)
	{
		if (!LaV25 || packet == null || packet.Length < 10)
		{
			return;
		}
		try
		{
			ushort op = BitConverter.ToUInt16(packet, 8);
			int declaredBE = packet.Length >= 4 ? ((packet[2] << 8) | packet[3]) : -1;
			int declaredLE = packet.Length >= 4 ? BitConverter.ToUInt16(packet, 2) : -1;
			bool sizeMatchBE = declaredBE >= 0 && declaredBE + 6 == packet.Length;
			bool sizeMatchLE = declaredLE >= 0 && declaredLE + 6 == packet.Length;
			string lengthEncoding = sizeMatchBE ? "BE" : (sizeMatchLE ? "LE" : "UNKNOWN");
			int declared = sizeMatchBE ? declaredBE : (sizeMatchLE ? declaredLE : declaredBE);
			bool fullEvidence = IsV25ReceiveFullOpcode(op) || _v25RxFullDumpCount < 256;
			if (fullEvidence)
			{
				_v25RxFullDumpCount++;
			}
			Form1.WriteLine(7, "V25RX|op=0x" + op.ToString("X4") + "|actualLen=" + packet.Length + "|declaredLen=" + declared + "|declaredBE=" + declaredBE + "|declaredLE=" + declaredLE + "|lengthEncoding=" + lengthEncoding + "|sizeMatchBE=" + (sizeMatchBE ? "1" : "0") + "|sizeMatchLE=" + (sizeMatchLE ? "1" : "0") + "|head=" + V25HexPrefix(packet, 64) + "|fullHex=" + (fullEvidence ? Converter.ToString(packet) : ""));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25RX_ERROR|worldId=" + WorldId + "|message=" + ex.Message);
		}
	}

	public void IDout()
	{
		try
		{
			if (Player != null)
			{
				World.conn.发送("用户登出|" + Player.Userid + "|" + World.IDMayChu);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "IDout()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	public void Dispose()
	{
		// V25TRACE: bắt caller của mọi Dispose kết nối V25 — dùng 1 lần khi
		// chưa xác định được ai ngắt phiên (client không gửi 0003, không封号).
		if (LaV25 && Player != null)
		{
			string v25stack = new System.Diagnostics.StackTrace(true).ToString().Replace("\r\n", " <- ");
			Form1.WriteLine(1, "V25TRACE|Dispose|stack=" + ((v25stack.Length > 500) ? v25stack.Substring(0, 500) : v25stack));
		}
		Dispose(flush: true);
	}

	public void Offline()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			挂机 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 离线挂机 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 离线挂机错误 " + ToString());
		}
	}

	public void 离线挂机()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			假人 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 离线假人 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 离线假人错误 " + ToString());
		}
	}

	public void TreoMatTrenDamMayKhiOffline()
	{
		if (CInfo.Server.Disconnect(CInfo.ConnId))
		{
			云挂机 = true;
			Form1.WriteLine(3, CInfo.WorldId + " 云挂机 " + ToString());
		}
		else
		{
			Form1.WriteLine(3, CInfo.WorldId + " 云挂机错误 " + ToString());
		}
	}

	public void DisposedOffline()
	{
		try
		{
			int num = CInfo.ConnId.ToInt32();
			int worldId = CInfo.WorldId;
			int num2 = 1;
			string text = ToString();
			num2 = 2;
			挂机 = false;
			假人 = false;
			云挂机 = false;
			m_Running = false;
			if (m_Buffer != null)
			{
				m_Buffer.Dispose();
				m_Buffer = null;
			}
			num2 = 3;
			if (自动断开 != null)
			{
				num2 = 4;
				自动断开.Enabled = false;
				num2 = 5;
				自动断开.Close();
				num2 = 6;
				自动断开.Dispose();
				num2 = 7;
				自动断开 = null;
				num2 = 8;
			}
			IDout();
			num2 = 9;
			if (Player != null)
			{
				num2 = 10;
				Player.Logout(World.IDMayChu + "线退出2");
				num2 = 11;
				Player.Dispose();
				num2 = 12;
			}
			num2 = 13;
			if (World.allConnectedChars.TryGetValue(CInfo.WorldId, out var value))
			{
				num2 = 14;
				World.allConnectedChars.TryRemove(CInfo.WorldId, out value);
				num2 = 15;
			}
			Player = null;
			num2 = 16;
			num2 = 17;
			if (World.list.TryGetValue(CInfo.WorldId, out var value2))
			{
				num2 = 18;
				World.list[CInfo.WorldId] = null;
			}
			num2 = 19;
			delWorldIdd();
			num2 = 20;
			value2 = null;
			Form1.WriteLine(3, "退出挂机连接ID[" + num + "]人物全服ID[" + worldId + "] IP地址[" + text + "] ExceStep:" + num2);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, " ProcessDisposedOffline()出错" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	private void Dispose(bool flush)
	{
		try
		{
			CInfo.Server.Disconnect(CInfo.ConnId);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, " Dispose(bool flush)出错|" + CInfo.WorldId + "|" + ToString() + " " + ex.Message);
		}
	}

	public void logout(SocketOperation enOperation, int errorCode)
	{
		try
		{
			int num = 1;
			if (!World.list.TryGetValue(CInfo.WorldId, out var value))
			{
				return;
			}
			num = 2;
			if (挂机 || 假人 || 云挂机)
			{
				return;
			}
			num = 3;
			int num2 = CInfo.ConnId.ToInt32();
			int worldId = CInfo.WorldId;
			string text = ToString() + ":" + CInfo.Port;
			挂机 = false;
			假人 = false;
			云挂机 = false;
			m_Running = false;
			num = 4;
			if (m_Buffer != null)
			{
				m_Buffer.Dispose();
				m_Buffer = null;
			}
			num = 5;
			if (自动断开 != null)
			{
				自动断开.Enabled = false;
				自动断开.Close();
				自动断开.Dispose();
				自动断开 = null;
			}
			num = 6;
			if (在线)
			{
				IDout();
				num = 7;
			}
			num = 8;
			if (Player != null)
			{
				num = 9;
				if (!Player.DangThoat)
				{
					num = 10;
					Player.Logout(World.IDMayChu + "线退出3");
					num = 11;
				}
				num = 12;
				Player.Dispose();
				num = 13;
			}
			num = 14;
			if (World.allConnectedChars.TryGetValue(CInfo.WorldId, out var value2))
			{
				num = 15;
				World.allConnectedChars.TryRemove(CInfo.WorldId, out value2);
				num = 16;
			}
			num = 17;
			Player = null;
			World.list[CInfo.WorldId] = null;
			delWorldIdd();
			num = 18;
			value = null;
			num = 19;
			Form1.WriteLine(3, "退出 连接ID[" + num2 + "]人物全服ID[" + worldId + "] IP地址[" + text + "] ExceStep:" + num);
		}
		catch
		{
		}
	}
}
