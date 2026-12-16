// import { useEffect, useState } from "react";
// import { useGames } from "@/entities/game";
import styles from "./GameCardList.module.css"

// const PAGE_SIZE = 12;

const GameCardList = () => {

  // Для будущего внедрения проведенных игр

  // const [page, setPage] = useState(0);
  // const { data } = useGames({ skip: page * PAGE_SIZE, take: PAGE_SIZE });
  //
  // useEffect(() => {
  //   if (data && data.length === 0 && page > 0) setPage((p) => p - 1);
  // }, [data, page]);
  //
  // const items = data ?? []

  return (
    <div className={styles.gameList}>
      <h1>В разработке</h1>
      {/*<ul className={styles.packList}>*/}
      {/*  {items.map((game) => (*/}
      {/*    <GameCard*/}
      {/*      key={game.gameId}*/}
      {/*      game={game}*/}
      {/*      cornerActions={<DeleteGameButton game={game} />}*/}
      {/*      mainAction={<EditGameButton gameId={game.gameId} />}*/}
      {/*    />*/}
      {/*  ))}*/}
      {/*</ul>*/}
    </div>
  );
};

export default GameCardList;