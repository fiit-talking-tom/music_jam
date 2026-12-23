import { useEffect, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { audioApi } from "@/entities/song/api/audio.api.ts";

export const audioKeys = {
  all: ["audio"] as const,
  file: (url: string) => [...audioKeys.all, url] as const,
};

export const useAudio = (url: string) => {
  const { data: blob } = useQuery({
    queryKey: audioKeys.file(url),
    queryFn: ({ signal }) => audioApi.getFile(url, signal),
    enabled: !!url,
    staleTime: Infinity,
  });

  const [loaded, setLoaded] = useState<{ blob: Blob; src: string }>();

  useEffect(() => {
    if (!blob) return;
    const src = URL.createObjectURL(blob);
    setLoaded({ blob, src });
    return () => URL.revokeObjectURL(src);
  }, [blob]);

  return loaded && loaded.blob === blob ? loaded.src : undefined;
};