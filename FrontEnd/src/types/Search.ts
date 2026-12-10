
export type SearchProjectResult = {
  id: number;
  nameProject: string;
  status: string;
  userId: number;
  createdByEmail?: string;
};

export type SearchResponse = SearchProjectResult[];
