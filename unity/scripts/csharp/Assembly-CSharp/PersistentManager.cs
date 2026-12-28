using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000671")]
public class PersistentManager : UnityService<PersistentManager>
{
	[Token(Token = "0x2000672")]
	public delegate void OnSaveStateCompletedHandler(RequestResult result, UpdatePlayerStateRequest request);

	[Token(Token = "0x2000673")]
	public delegate void OnSaveStatesCompletedHandler(RequestResult result, UpdatePlayerStatesRequest request);

	[Token(Token = "0x2000674")]
	public delegate void OnLoadStateCompletedHandler(RequestResult result, FetchPlayerStateRequest request);

	[Token(Token = "0x2000675")]
	public delegate void OnLoadAllStatesCompletedHandler(RequestResult result, FetchAllPlayerStatesRequest request);

	[Token(Token = "0x2000676")]
	public delegate void OnSaveSingleSplinteredStateCompletedHandler(RequestResult result, UpdateSingleSplinteredStateRequest request);

	[Token(Token = "0x2000677")]
	public delegate void OnSaveMultipleSplinteredStatesCompletedHandler(RequestResult result, UpdateMultipleSplinteredStatesRequest request);

	[Token(Token = "0x2000678")]
	public delegate void OnLoadSingleSplinteredStateCompletedHandler(RequestResult result, GetSingleSplinteredStateRequest request);

	[Token(Token = "0x2000679")]
	public delegate void OnLoadMultipleSplinteredStatesCompletedHandler(RequestResult result, GetMultipleSplinteredStatesRequest request);

	[Token(Token = "0x600252B")]
	[Address(RVA = "0x186EE14", Offset = "0x186EE14", VA = "0x186EE14")]
	public PersistentManager()
	{
	}

	[Token(Token = "0x600252C")]
	[Address(RVA = "0x186EE64", Offset = "0x186EE64", VA = "0x186EE64")]
	public void SaveState(State state, OnSaveStateCompletedHandler onCompleted)
	{
	}

	[Token(Token = "0x600252D")]
	[Address(RVA = "0x186EF98", Offset = "0x186EF98", VA = "0x186EF98")]
	public void SaveStates(List<State> states, OnSaveStatesCompletedHandler onCompleted)
	{
	}

	[Token(Token = "0x600252E")]
	[Address(RVA = "0x186F0CC", Offset = "0x186F0CC", VA = "0x186F0CC")]
	public void LoadState(string key, OnLoadStateCompletedHandler onCompleted)
	{
	}

	[Token(Token = "0x600252F")]
	[Address(RVA = "0x186F20C", Offset = "0x186F20C", VA = "0x186F20C")]
	public void LoadAllStates(OnLoadAllStatesCompletedHandler onCompleted, [Optional] string optionnalPublicMirrorID)
	{
	}

	[Token(Token = "0x6002530")]
	[Address(RVA = "0x186F340", Offset = "0x186F340", VA = "0x186F340")]
	public static State CreateState(string key)
	{
		return null;
	}

	[Token(Token = "0x6002531")]
	[Address(RVA = "0x186F3DC", Offset = "0x186F3DC", VA = "0x186F3DC")]
	public void SaveSingleSplinteredState(SplinteredState state, OnSaveSingleSplinteredStateCompletedHandler onCompleted)
	{
	}

	[Token(Token = "0x6002532")]
	[Address(RVA = "0x186F510", Offset = "0x186F510", VA = "0x186F510")]
	public void SaveMultipleSplinteredStates(List<SplinteredState> states, OnSaveMultipleSplinteredStatesCompletedHandler onCompleted)
	{
	}

	[Token(Token = "0x6002533")]
	[Address(RVA = "0x186F644", Offset = "0x186F644", VA = "0x186F644")]
	public void LoadSingleSplinteredState(string stateName, string objectId, OnLoadSingleSplinteredStateCompletedHandler onCompleted, string segment = "")
	{
	}

	[Token(Token = "0x6002534")]
	[Address(RVA = "0x186F790", Offset = "0x186F790", VA = "0x186F790")]
	public void LoadMutlipleSplinteredStates(string stateName, OnLoadMultipleSplinteredStatesCompletedHandler onCompleted, string segment = "")
	{
	}

	[Token(Token = "0x6002535")]
	[Address(RVA = "0x186F8CC", Offset = "0x186F8CC", VA = "0x186F8CC")]
	public static SplinteredState CreateSplinteredState(string stateName, string objectId, string segment = "")
	{
		return null;
	}
}
