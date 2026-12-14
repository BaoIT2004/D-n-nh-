export type Project = {
  id: number;
  nameProject: string;
  email: string;
  status: string;
  createdAt: string;
  userId: number;
};

export type ProjectResponse = {
  nameProject: string;
  status: string;
};

export type ProjectInvitationResponse = {
  id: number;
  projectId: number;
  projectName: string;
  invitedUserId: number;
  invitedByUserId: number;
  invitedUserEmail?: string;
  invitedByUserEmail?: string;
  status: string;
};

export type UpdateProject = {
  projectId: number;
  nameProject: string;
  status: string;
};
