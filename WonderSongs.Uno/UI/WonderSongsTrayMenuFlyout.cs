#if !HAS_UNO || DESKTOP
using WonderSongs.Core;

namespace WonderSongs.UI;

[QuickMarkup("""
    private bool IsPlaying = false;
    <DesktopMenuFlyout>
        <MenuFlyoutItem @Click+=`
            if (!IsPlaying) playable.Play();
            else playable.Pause();
        `
            Text=`IsPlaying ? "Pause" : "Resume"`
            Icon=<SymbolIcon Symbol=`IsPlaying ? Symbol.Pause : Symbol.Play` />
        />
        <MenuFlyoutItem Text="Exit" Icon=<SymbolIcon Symbol=Cancel /> @Click+=`Environment.Exit(0)` />
    </DesktopMenuFlyout>
    """)]
partial class WonderSongsTrayMenuFlyout : IQuickMarkupComponent<DesktopMenuFlyout> {
    
    WonderSongsPlayable playable;
    public WonderSongsTrayMenuFlyout(WonderSongsPlayable playable)
    {
        this.playable = playable;
        Init();
        playable.IsPlayingProperty.ApplyAndRegisterForNewValue((_, x) =>
        {
            if (MarkupNode.DispatcherQueue.HasThreadAccess)
            {
                Action();
            }
            else
            {
                MarkupNode.DispatcherQueue.TryEnqueue(Action);
            }
            void Action()
            {
                IsPlaying = x;
            }
        });
    }
}
#endif
