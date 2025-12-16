export interface Member {
  position: string;
  name: string;
  photo: string;
  year: string;
}

export interface Plancha {
  id: string;
  number: number;
  name: string;
  slogan: string;
  color: string;
  proposals: string[];
  members: Member[];
}

export interface Career {
    id: string;
    name: string;
    icon: React.ReactNode;
    planchas: Plancha[];
    // 👇 agrega esta línea
    bannerImage: string;
}


export interface VoteResults {
  [careerId: string]: {
    [planchaId: string]: number;
  };
}

export interface UserVotes {
  [careerId: string]: string | null; // planchaId or null
}
