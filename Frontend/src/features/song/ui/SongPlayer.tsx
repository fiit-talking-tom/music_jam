import { useAudioPlayer } from "@/shared/lib/audio";
import { AudioToolbar } from "@/shared/ui/AudioToolBar/AudioToolBar.tsx";
import { useEffect } from "react";
import { useAudio } from "@/entities/song/api/audio.queries.ts";

type Props = {
  title: string;
  songUrl: string;
  playing?: boolean;
  onReadyChange?: (ready: boolean) => void;
};

export function SongPlayer({ title, songUrl, playing, onReadyChange }: Props) {
  const { audioProps, isPlaying, currentTime, duration, toggle, seek, play, pause } =
    useAudioPlayer();
  const audioSrc = useAudio(songUrl);
  const ready = !!duration;

  useEffect(() => {
    onReadyChange?.(!!duration);
    return () => onReadyChange?.(false);
  }, [duration, onReadyChange]);

  useEffect(() => {
    if (playing === undefined) return;
    if (!playing) pause();
    else if (ready) play();
  }, [playing, ready, play, pause]);

  return (
    <>
      <audio {...audioProps} src={audioSrc} />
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