import { useAudioPlayer } from "@/shared/lib/audio";
import { AudioToolbar } from "@/shared/ui/AudioToolBar/AudioToolBar.tsx";
import { useEffect } from "react";

type Props = {
  title: string;
  songUrl: string;
  playing?: boolean;
  onReadyChange?: (ready: boolean) => void;
};

export function SongPlayer({ title, songUrl, playing, onReadyChange }: Props) {
  const { audioProps, isPlaying, currentTime, duration, toggle, seek, play, pause } =
    useAudioPlayer();

  useEffect(() => {
    onReadyChange?.(!!duration);
    return () => onReadyChange?.(false);
  }, [duration, onReadyChange]);

  useEffect(() => {
    if (playing === undefined) return;
    if (playing) play();
    else pause();
  }, [playing, play, pause]);

  return (
    <>
      <audio {...audioProps} src={songUrl} preload="metadata" />
      <AudioToolbar
        title={title}
        isPlaying={isPlaying}
        currentTime={currentTime}
        duration={duration}
        disabled={!duration}
        onToggle={toggle}
        onSeek={seek}
      />
    </>
  );
}