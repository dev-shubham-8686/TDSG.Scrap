export const navigateBasedOnRequest = (
    navigate: (path: string, options?: any) => void,
    isFromAllRequest: boolean,
    isApproverRequest: boolean
  ) => {
    const state = isFromAllRequest
      ? { currentTabState: "isFromAllRequest" }
      : isApproverRequest
      ? { currentTabState: "isApproverRequest" }
      : null;
  
    navigate("/", state ? { state } : undefined);
  };
  