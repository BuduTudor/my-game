import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";

interface ThemeRow {
  id: string;
  name: string;
  finished: boolean;
  questions: QuestionCell[];
}

interface QuestionCell {
  id: string;
  price: number;
  answered: boolean;
  selected: boolean;
  selectable: boolean;
}

@Component({
  imports: [],
  selector: 'mg-session-questions',
  templateUrl: './session-questions.component.html',
})
export class SessionQuestionsComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  canSelectQuestions = computed(() => {
    const state = this.sessionStateService.state();
    return state.RunningState == SessionRunningState.Running &&
      state.PlayAreaState == SessionPlayAreaState.DisplayingQuestions &&
      state.Action.Kind == SessionActionKind.SelectQuestion &&
      state.Action.Actor == this.profileService.userId()
  });
  answeredQuestions = computed(() => new Set(this.sessionStateService.state().AnsweredQuestions));
  themes = computed<ThemeRow[]>(() => {
    const pack = this.sessionStateService.package();
    const state = this.sessionStateService.state();
    const answeredQuestions = this.answeredQuestions();
    const canSelectQuestions = this.canSelectQuestions();
    const themes: ThemeRow[] = [];
    const round = pack.Rounds[state.CurrentRound - 1];
    let maximumNumberOfQuestions = 0;
    for (const theme of round.Themes) {
      maximumNumberOfQuestions = Math.max(maximumNumberOfQuestions, theme.Questions.length);
    }
    for (const theme of round.Themes) {
      const themeRow = {
        id: theme.Id,
        name: theme.Name,
        finished: theme.Questions.every(question => answeredQuestions.has(question.Id)),
        questions: theme.Questions.map(question => ({
          id: question.Id,
          price: question.DisplayPrice,
          answered: answeredQuestions.has(question.Id),
          selected: state.CurrentQuestion == question.Id,
          selectable: canSelectQuestions && !answeredQuestions.has(question.Id)
        }))
      };

      for (let i = themeRow.questions.length; i < maximumNumberOfQuestions; ++i) {
        themeRow.questions.push({
          id: `${theme.Id} - ${i.toString()}`,
          price: 0,
          answered: true,
          selected: false,
          selectable: false
        });
      }

      themes.push(themeRow);
    }

    return themes;
  })
  isVisible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingQuestions;
  });

  selectQuestion(question: QuestionCell) {
    if (!question.selectable)
      return;

    this.sessionStateService.sessionHub()?.selectQuestion(question.id);
  }

  protected cellClass(question: QuestionCell): string {
    const layout = 'flex items-center justify-center text-center min-w-0 [overflow-wrap:break-word] text-[40px] border border-white/10 rounded-sm';
    if (question.selected) return `${layout} bg-neon-500 text-zinc-100 animate-selected-question`;
    if (question.selectable) return `${layout} bg-zinc-900/40 text-neon-400 cursor-pointer hover:bg-neon-400/10 hover:border-neon-400/50`;
    return `${layout} bg-zinc-900/40 text-neon-400`;
  }
}
