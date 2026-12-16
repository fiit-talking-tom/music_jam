import { useCallback, useRef, useState } from "react";
import toast from "react-hot-toast";

let activeAudio: HTMLAudioElement | null = null;
let pausedByHost: HTMLAudioElement | null = null;

export function pauseActiveAudio() {
  if (!activeAudio) return;
  pausedByHost = activeAudio;
  activeAudio.pause();
}

export function resumePausedAudio() {
  pausedByHost?.play().catch((err) => toast.error(`Resume failed: ${err}`));
  pausedByHost = null;
}

export function useAudioPlayer() {
  const audioRef = useRef<HTMLAudioElement | null>(null);
  const [isPlaying, setIsPlaying] = useState(false);
  const [currentTime, setCurrentTime] = useState(0);
  const [duration, setDuration] = useState(0);

  const toggle = useCallback(async () => {
    const audio = audioRef.current;
    if (!audio) return;
    if (audio.paused) {
      await audio.play();
    } else {
      audio.pause();
    }
  }, []);

  const seek = useCallback((time: number) => {
    if (audioRef.current) audioRef.current.currentTime = time;
    setCurrentTime(time);
  }, []);

  const reset = useCallback(() => {
    audioRef.current?.pause();
    seek(0);
  }, [seek]);

  const play = useCallback(async () => {
    try {
      await audioRef.current?.play();
    } catch (err) {
      toast.error(`Audio play failed: ${err}`);
    }
  }, []);

  const pause = useCallback(() => audioRef.current?.pause(), []);

  const audioProps = {
    ref: audioRef,
    onPlay: (e: React.SyntheticEvent<HTMLAudioElement>) => {
      const audio = e.currentTarget;
      if (activeAudio && activeAudio !== audio) activeAudio.pause();
      activeAudio = audio;
      setIsPlaying(true);
    },
    onPause: (e: React.SyntheticEvent<HTMLAudioElement>) => {
      if (activeAudio === e.currentTarget) activeAudio = null;
      setIsPlaying(false);
    },
    onEnded: () => setIsPlaying(false),
    onTimeUpdate: () => setCurrentTime(audioRef.current?.currentTime ?? 0),
    onLoadedMetadata: () => setDuration(audioRef.current?.duration ?? 0),
  };

  return { audioProps, isPlaying, currentTime, duration, toggle, seek, reset, play, pause };
}