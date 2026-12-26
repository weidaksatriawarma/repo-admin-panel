using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace MyFirstMod;

// API keys, encrypted by Windows for this user account and kept outside the game folder, so that
// sharing a mod profile, a config folder or a log never passes a key on.
public static class ApiKeys
{
	[StructLayout(LayoutKind.Sequential)]
	private struct Blob
	{
		public int Length;

		public IntPtr Data;
	}

	[DllImport("crypt32.dll", SetLastError = true)]
	private static extern bool CryptProtectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, ref Blob output);

	[DllImport("crypt32.dll", SetLastError = true)]
	private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved, IntPtr prompt, int flags, ref Blob output);

	[DllImport("kernel32.dll")]
	private static extern IntPtr LocalFree(IntPtr memory);

	// Never a dialog box from Windows.
	private const int Quiet = 1;

	private static string PathFor(string provider) =>
		Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DewataLingo", provider + ".key");

	private static byte[] Run(byte[] data, bool protect)
	{
		Blob input = new Blob { Length = data.Length, Data = Marshal.AllocHGlobal(data.Length) }, output = default;
		try
		{
			Marshal.Copy(data, 0, input.Data, data.Length);
			bool done = protect
				? CryptProtectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, Quiet, ref output)
				: CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, Quiet, ref output);
			if (!done)
			{
				return null;
			}
			byte[] result = new byte[output.Length];
			Marshal.Copy(output.Data, result, 0, output.Length);
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(input.Data);
			if (output.Data != IntPtr.Zero)
			{
				LocalFree(output.Data);
			}
		}
	}

	// False if it could not be encrypted or written. A key is never stored in the open.
	public static bool Save(string provider, string key)
	{
		try
		{
			byte[] sealedKey = Run(Encoding.UTF8.GetBytes(key), protect: true);
			if (sealedKey == null)
			{
				return false;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(PathFor(provider)));
			File.WriteAllBytes(PathFor(provider), sealedKey);
			return true;
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is DllNotFoundException)
		{
			Plugin.Logger.LogWarning("The key was not saved: " + error.GetType().Name);
			return false;
		}
	}

	public static string Load(string provider)
	{
		try
		{
			if (!File.Exists(PathFor(provider)))
			{
				return "";
			}
			byte[] key = Run(File.ReadAllBytes(PathFor(provider)), protect: false);
			return key == null ? "" : Encoding.UTF8.GetString(key);
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is DllNotFoundException)
		{
			Plugin.Logger.LogWarning("The key was not read: " + error.GetType().Name);
			return "";
		}
	}

	public static void Remove(string provider)
	{
		try
		{
			File.Delete(PathFor(provider));
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
		{
			Plugin.Logger.LogWarning("The key was not removed: " + error.GetType().Name);
		}
	}
}
